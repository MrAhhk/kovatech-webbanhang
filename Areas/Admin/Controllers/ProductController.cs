using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Helpers;
using WebBanHang.Models;
using WebBanHang.Repositories;
using WebBanHang.Services;

namespace WebBanHang.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = SD.Policy_ManageOrders)]
public class ProductController(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IImageStorage imageStorage) : Controller
{
    public async Task<IActionResult> Index(string? keyword, int? categoryId, string? sortOrder, int page = 1)
    {
        const int pageSize = 8;
        page = Math.Max(1, page);

        var (items, total) = await productRepository.SearchPagedAsync(keyword, categoryId, sortOrder, page, pageSize);
        await LoadCategoriesAsync(categoryId);

        var vm = new ProductListViewModel
        {
            Items = items,
            CurrentPage = page,
            TotalItems = total,
            TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize)),
            Keyword = keyword,
            CategoryId = categoryId,
            SortOrder = sortOrder
        };

        return View(vm);
    }

    public async Task<IActionResult> Display(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    public async Task<IActionResult> Add()
    {
        await LoadCategoriesAsync();
        return View(new ProductFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(ProductFormViewModel model)
    {
        ValidateFiles(model);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var product = new Product
        {
            Name = model.Name,
            Price = model.Price,
            Description = model.Description,
            CategoryId = model.CategoryId,
            StockQuantity = model.StockQuantity
        };

        if (model.ImageFile is not null)
            product.ImageUrl = await imageStorage.SaveAsync(model.ImageFile);

        if (model.ImageFiles is { Count: > 0 })
        {
            foreach (var file in model.ImageFiles)
            {
                var url = await imageStorage.SaveAsync(file);
                product.Images.Add(new ProductImage { Url = url });
            }
        }

        await productRepository.AddAsync(product);
        TempData["Message"] = $"Đã thêm sản phẩm {product.Name}";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product is null) return NotFound();

        await LoadCategoriesAsync(product.CategoryId);
        return View(new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Description = product.Description,
            CategoryId = product.CategoryId,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl,
            ExistingImages = product.Images,
            RowVersion = product.RowVersion
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, ProductFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        ValidateFiles(model);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var existing = await productRepository.GetByIdAsync(id);
        if (existing is null) return NotFound();

        existing.Name = model.Name;
        existing.Price = model.Price;
        existing.Description = model.Description;
        existing.CategoryId = model.CategoryId;
        existing.StockQuantity = model.StockQuantity;

        if (model.ImageFile is not null)
        {
            imageStorage.Delete(existing.ImageUrl);
            existing.ImageUrl = await imageStorage.SaveAsync(model.ImageFile);
        }

        if (model.ImageFiles is { Count: > 0 })
        {
            foreach (var file in model.ImageFiles)
            {
                var url = await imageStorage.SaveAsync(file);
                existing.Images.Add(new ProductImage { Url = url });
            }
        }

        try
        {
            await productRepository.UpdateAsync(existing, model.RowVersion);
            TempData["Message"] = $"Đã cập nhật sản phẩm {existing.Name}";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError(string.Empty, "Dữ liệu đã bị người khác thay đổi. Vui lòng tải lại trang.");
            await LoadCategoriesAsync(model.CategoryId);
            model.ExistingImages = existing.Images;
            return View(model);
        }
    }

    [Authorize(Policy = SD.Policy_DeleteProducts)]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = SD.Policy_DeleteProducts)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await productRepository.SoftDeleteAsync(id);
        TempData["Message"] = "Đã chuyển sản phẩm vào thùng rác";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = SD.Policy_DeleteProducts)]
    public async Task<IActionResult> Trash()
    {
        var deleted = await productRepository.GetDeletedAsync();
        return View(deleted);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = SD.Policy_DeleteProducts)]
    public async Task<IActionResult> Restore(int id)
    {
        await productRepository.RestoreAsync(id);
        TempData["Message"] = "Đã khôi phục sản phẩm";
        return RedirectToAction(nameof(Trash));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = SD.Policy_DeleteProducts)]
    public async Task<IActionResult> PermanentDelete(int id)
    {
        var product = await productRepository.GetByIdAsync(id, includeDeleted: true);
        if (product is not null)
        {
            imageStorage.Delete(product.ImageUrl);
            foreach (var img in product.Images)
                imageStorage.Delete(img.Url);

            await productRepository.PermanentDeleteAsync(id);
            TempData["Message"] = "Đã xóa vĩnh viễn sản phẩm và file ảnh";
        }
        return RedirectToAction(nameof(Trash));
    }

    private void ValidateFiles(ProductFormViewModel model)
    {
        if (model.ImageFile is not null && !imageStorage.IsValid(model.ImageFile, out var err))
            ModelState.AddModelError(nameof(ProductFormViewModel.ImageFile), err);

        if (model.ImageFiles is { Count: > 0 })
        {
            foreach (var file in model.ImageFiles)
            {
                if (!imageStorage.IsValid(file, out var subErr))
                {
                    ModelState.AddModelError(nameof(ProductFormViewModel.ImageFiles), $"{file.FileName}: {subErr}");
                    break;
                }
            }
        }
    }

    private async Task LoadCategoriesAsync(int? selectedId = null)
    {
        var categories = await categoryRepository.GetAllAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
    }
}

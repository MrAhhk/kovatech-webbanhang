using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebBanHang.Helpers;
using WebBanHang.Models;
using WebBanHang.Repositories;

namespace WebBanHang.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = SD.Policy_AdminOnly)]
public class CategoryController(ICategoryRepository categoryRepository) : Controller
{
    public async Task<IActionResult> Index()
    {
        var categories = await categoryRepository.GetAllAsync();
        return View(categories);
    }

    public IActionResult Add() => View(new Category());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Category model)
    {
        if (!ModelState.IsValid) return View(model);
        await categoryRepository.AddAsync(model);
        TempData["Message"] = $"Đã thêm danh mục {model.Name}";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null) return NotFound();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, Category model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);

        var existing = await categoryRepository.GetByIdAsync(id);
        if (existing is null) return NotFound();

        existing.Name = model.Name;
        await categoryRepository.UpdateAsync(existing);
        TempData["Message"] = $"Đã cập nhật danh mục {existing.Name}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (await categoryRepository.HasProductsAsync(id))
        {
            TempData["Error"] = "Không thể xóa danh mục đang có sản phẩm";
            return RedirectToAction(nameof(Index));
        }

        await categoryRepository.DeleteAsync(id);
        TempData["Message"] = "Đã xóa danh mục";
        return RedirectToAction(nameof(Index));
    }
}

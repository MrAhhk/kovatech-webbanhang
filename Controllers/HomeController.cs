using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebBanHang.Models;
using WebBanHang.Repositories;

namespace WebBanHang.Controllers;

public class HomeController(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository) : Controller
{
    public async Task<IActionResult> Index(string? keyword, int? categoryId, string? sortOrder, int page = 1)
    {
        const int pageSize = 8;
        page = Math.Max(1, page);

        var (items, total) = await productRepository.SearchPagedAsync(keyword, categoryId, sortOrder, page, pageSize);
        var categories = await categoryRepository.GetAllAsync();

        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);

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

    public async Task<IActionResult> Details(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    public IActionResult ApiDemo() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}

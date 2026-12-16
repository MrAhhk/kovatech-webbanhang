using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using WebBanHang.Helpers;
using WebBanHang.Models;
using WebBanHang.Models.Dtos;
using WebBanHang.Repositories;
using WebBanHang.Services;

namespace WebBanHang.Controllers.Api;

[ApiController]
[Route("api/products")]
public class ProductApiController(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IImageStorage imageStorage) : ControllerBase
{
    [HttpGet]
    [OutputCache(Duration = 30, VaryByQueryKeys = ["keyword", "categoryId", "sortOrder", "page", "pageSize"])]
    public async Task<ActionResult<PagedResultDto<ProductDto>>> GetProducts(
        [FromQuery] string? keyword,
        [FromQuery] int? categoryId,
        [FromQuery] string? sortOrder,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 8)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var (items, total) = await productRepository.SearchPagedAsync(keyword, categoryId, sortOrder, page, pageSize);
        var dtos = items.Select(ToDto).ToList();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));

        return Ok(new PagedResultDto<ProductDto>(dtos, page, pageSize, total, totalPages));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product is null) return NotFound(new { message = "Không tìm thấy sản phẩm" });
        return Ok(ToDto(product));
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = $"Identity.Application,{JwtBearerDefaults.AuthenticationScheme}", Roles = SD.Role_Admin)]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductDto dto)
    {
        var category = await categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category is null)
            return BadRequest(new { message = "Danh mục không tồn tại" });

        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId
        };

        await productRepository.AddAsync(product);
        var created = await productRepository.GetByIdAsync(product.Id);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ToDto(created!));
    }

    [HttpPut("{id:int}")]
    [Authorize(AuthenticationSchemes = $"Identity.Application,{JwtBearerDefaults.AuthenticationScheme}", Roles = SD.Role_Admin)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var existing = await productRepository.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Không tìm thấy sản phẩm" });

        var category = await categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category is null) return BadRequest(new { message = "Danh mục không tồn tại" });

        existing.Name = dto.Name;
        existing.Price = dto.Price;
        existing.Description = dto.Description;
        existing.StockQuantity = dto.StockQuantity;
        existing.CategoryId = dto.CategoryId;

        await productRepository.UpdateAsync(existing);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(AuthenticationSchemes = $"Identity.Application,{JwtBearerDefaults.AuthenticationScheme}", Roles = SD.Role_Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await productRepository.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Không tìm thấy sản phẩm" });

        await productRepository.SoftDeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id:int}/image")]
    [Authorize(AuthenticationSchemes = $"Identity.Application,{JwtBearerDefaults.AuthenticationScheme}", Roles = SD.Role_Admin)]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        var existing = await productRepository.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Không tìm thấy sản phẩm" });

        if (!imageStorage.IsValid(file, out var error))
            return BadRequest(new { message = error });

        var url = await imageStorage.SaveAsync(file);
        existing.ImageUrl = url;
        await productRepository.UpdateAsync(existing);

        return Ok(new { imageUrl = url });
    }

    private static ProductDto ToDto(Product p) => new(
        p.Id,
        p.Name,
        p.Price,
        p.Description,
        p.ImageUrl,
        p.StockQuantity,
        p.CategoryId,
        p.Category?.Name,
        p.Images.Select(i => i.Url).ToList());
}

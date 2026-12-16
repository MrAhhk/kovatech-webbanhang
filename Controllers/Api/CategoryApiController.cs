using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebBanHang.Helpers;
using WebBanHang.Models;
using WebBanHang.Models.Dtos;
using WebBanHang.Repositories;

namespace WebBanHang.Controllers.Api;

[ApiController]
[Route("api/categories")]
public class CategoryApiController(ICategoryRepository categoryRepository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
    {
        var categories = await categoryRepository.GetAllAsync();
        return Ok(categories.Select(c => new CategoryDto(c.Id, c.Name, c.Products.Count)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null) return NotFound();
        return Ok(new CategoryDto(category.Id, category.Name, category.Products.Count));
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = $"Identity.Application,{JwtBearerDefaults.AuthenticationScheme}", Roles = SD.Role_Admin)]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryDto dto)
    {
        var category = new Category { Name = dto.Name };
        await categoryRepository.AddAsync(category);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, new CategoryDto(category.Id, category.Name, 0));
    }

    [HttpPut("{id:int}")]
    [Authorize(AuthenticationSchemes = $"Identity.Application,{JwtBearerDefaults.AuthenticationScheme}", Roles = SD.Role_Admin)]
    public async Task<IActionResult> Update(int id, [FromBody] CreateCategoryDto dto)
    {
        var existing = await categoryRepository.GetByIdAsync(id);
        if (existing is null) return NotFound();

        existing.Name = dto.Name;
        await categoryRepository.UpdateAsync(existing);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(AuthenticationSchemes = $"Identity.Application,{JwtBearerDefaults.AuthenticationScheme}", Roles = SD.Role_Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await categoryRepository.GetByIdAsync(id);
        if (existing is null) return NotFound();

        if (await categoryRepository.HasProductsAsync(id))
            return Conflict(new { message = "Không thể xóa danh mục đang có sản phẩm" });

        await categoryRepository.DeleteAsync(id);
        return NoContent();
    }
}

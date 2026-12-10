
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // GET: api/Category
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();

        var response = categories.Select(c => new CategoryResponseDto
        {
            CategoryId = c.CategoryId,
            CategoryName = c.CategoryName,
            Description = c.Description
        });

        return Ok(response);
    }

    // GET: api/Category/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);

        if (category == null)
            return NotFound(new { message = "Category not found" });

        var response = new CategoryResponseDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description
        };

        return Ok(response);
    }

    // POST: api/Category
    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        var category = new Category
        {
            CategoryName = dto.CategoryName,
            Description = dto.Description
        };

        var created = await _categoryService.CreateCategoryAsync(category);

        var response = new CategoryResponseDto
        {
            CategoryId = created.CategoryId,
            CategoryName = created.CategoryName,
            Description = created.Description
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.CategoryId },
            response
        );
    }

    // PUT: api/Category/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
    {
        var category = new Category
        {
            CategoryId = id,
            CategoryName = dto.CategoryName,
            Description = dto.Description
        };

        var updated = await _categoryService.UpdateCategoryAsync(id, category);

        if (!updated)
            return NotFound(new { message = "Category not found" });

        return Ok(new { message = "Category updated successfully" });
    }

    // DELETE: api/Category/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _categoryService.DeleteCategoryAsync(id);

        if (!deleted)
            return NotFound(new { message = "Category not found" });

        return Ok(new { message = "Category deleted successfully" });
    }
}

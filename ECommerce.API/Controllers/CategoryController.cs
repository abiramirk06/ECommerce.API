
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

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

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();

        var response = categories.Select(c => new CategoryResponseDto
        {
            CategoryId = c.CategoryId,
            CategoryName = c.CategoryName,
            Description = c.Description
        }).ToList();

        return Ok(ApiResponseHelper.Success(
            response, "Categories retrieved successfully"));
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);

        if (category == null)
            return NotFound(ApiResponseHelper.Failure<CategoryResponseDto>(
                "Category not found"));

        var response = new CategoryResponseDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description
        };

        return Ok(ApiResponseHelper.Success(
            response, "Category retrieved successfully"));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        var category = new Category
        {
            CategoryName = dto.CategoryName,
            Description = dto.Description
        };

        try
        {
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
                ApiResponseHelper.Success(
                    response, "Category created successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponseHelper.Failure<CategoryResponseDto>(
                ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
    {
        var category = new Category
        {
            CategoryId = id,
            CategoryName = dto.CategoryName,
            Description = dto.Description
        };

        try
        {
            var updated = await _categoryService.UpdateCategoryAsync(id, category);

            if (!updated)
                return NotFound(ApiResponseHelper.Failure<object>(
                    "Category not found"));

            return Ok(ApiResponseHelper.Success<object>(
                null, "Category updated successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponseHelper.Failure<object>(ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _categoryService.DeleteCategoryAsync(id);

        if (!deleted)
            return NotFound(ApiResponseHelper.Failure<object>(
                "Category not found"));

        return Ok(ApiResponseHelper.Success<object>(
            null, "Category deleted successfully"));
    }
}

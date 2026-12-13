
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productService.GetAllProductsAsync();

        var response = products.Select(p => new ProductResponseDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Description = p.Description,
            Price = p.Price,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.CategoryName,
            AvailableStock = p.Inventory?.AvailableStock ?? 0,
            ReorderLevel = p.Inventory?.ReorderLevel ?? 0
        }).ToList();

        return Ok(ApiResponseHelper.Success(
            response, "Products retrieved successfully"));
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
            return NotFound(ApiResponseHelper.Failure<ProductResponseDto>(
                "Product not found"));

        var response = new ProductResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.CategoryName,
            AvailableStock = product.Inventory?.AvailableStock ?? 0,
            ReorderLevel = product.Inventory?.ReorderLevel ?? 0
        };

        return Ok(ApiResponseHelper.Success(
            response, "Product retrieved successfully"));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var product = new Product
        {
            ProductName = dto.ProductName,
            Description = dto.Description,
            Price = dto.Price,
            CategoryId = dto.CategoryId
        };

        try
        {
            var created = await _productService.CreateProductAsync(product);

            var response = new ProductResponseDto
            {
                ProductId = created.ProductId,
                ProductName = created.ProductName,
                Description = created.Description,
                Price = created.Price,
                CategoryId = created.CategoryId,
                CategoryName = created.Category?.CategoryName,
                AvailableStock = created.Inventory?.AvailableStock ?? 0,
                ReorderLevel = created.Inventory?.ReorderLevel ?? 0
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.ProductId },
                ApiResponseHelper.Success(
                    response, "Product created successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponseHelper.Failure<ProductResponseDto>(
                ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
    {
        var product = new Product
        {
            ProductId = id,
            ProductName = dto.ProductName,
            Description = dto.Description,
            Price = dto.Price,
            CategoryId = dto.CategoryId
        };

        try
        {
            var updated = await _productService.UpdateProductAsync(id, product);

            if (!updated)
                return NotFound(ApiResponseHelper.Failure<object>(
                    "Product not found"));

            return Ok(ApiResponseHelper.Success<object>(
                null, "Product updated successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponseHelper.Failure<object>(ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productService.DeleteProductAsync(id);

        if (!deleted)
            return NotFound(ApiResponseHelper.Failure<object>(
                "Product not found"));

        return Ok(ApiResponseHelper.Success<object>(
            null, "Product deleted successfully"));
    }
}

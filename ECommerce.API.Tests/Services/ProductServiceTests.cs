
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using ECommerce.API.Services;
using Moq;
using Xunit;

namespace ECommerce.API.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _service = new ProductService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetAllProductsAsync_ReturnsProducts()
    {
        var products = new List<Product>
        {
            new Product { ProductId = 1, ProductName = "Laptop", Price = 50000 },
            new Product { ProductId = 2, ProductName = "Mobile", Price = 20000 }
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(products);

        var result = await _service.GetAllProductsAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetProductByIdAsync_ReturnsProduct()
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 50000
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        var result = await _service.GetProductByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Laptop", result.ProductName);
    }

    [Fact]
    public async Task CreateProductAsync_WithValidCategory_CreatesProduct()
    {
        var product = new Product
        {
            ProductName = "Laptop",
            Price = 50000,
            CategoryId = 1
        };

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        _repositoryMock
            .Setup(r => r.AddAsync(product))
            .ReturnsAsync((Product p) =>
            {
                p.ProductId = 1;
                return p;
            });

        var result = await _service.CreateProductAsync(product);

        Assert.Equal(1, result.ProductId);
        _repositoryMock.Verify(r => r.AddAsync(product), Times.Once);
    }

    [Fact]
    public async Task CreateProductAsync_WithInvalidCategory_ThrowsException()
    {
        var product = new Product
        {
            ProductName = "Laptop",
            Price = 50000,
            CategoryId = 99
        };

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(99))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateProductAsync(product));

        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task UpdateProductAsync_WithValidCategory_ReturnsTrue()
    {
        var existingProduct = new Product
        {
            ProductId = 1,
            ProductName = "Old Laptop",
            Price = 40000,
            CategoryId = 1
        };

        var updatedProduct = new Product
        {
            ProductId = 1,
            ProductName = "New Laptop",
            Price = 50000,
            CategoryId = 2
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingProduct);

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(2))
            .ReturnsAsync(true);

        var result = await _service.UpdateProductAsync(1, updatedProduct);

        Assert.True(result);
        Assert.Equal("New Laptop", existingProduct.ProductName);
        _repositoryMock.Verify(r => r.UpdateAsync(existingProduct), Times.Once);
    }

    [Fact]
    public async Task UpdateProductAsync_WithInvalidCategory_ThrowsException()
    {
        var existingProduct = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            CategoryId = 1
        };

        var updatedProduct = new Product
        {
            ProductId = 1,
            ProductName = "Laptop Pro",
            CategoryId = 99
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingProduct);

        _repositoryMock
            .Setup(r => r.CategoryExistsAsync(99))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateProductAsync(1, updatedProduct));

        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task DeleteProductAsync_WhenProductExists_ReturnsTrue()
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop"
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        var result = await _service.DeleteProductAsync(1);

        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(product), Times.Once);
    }

    [Fact]
    public async Task DeleteProductAsync_WhenProductDoesNotExist_ReturnsFalse()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var result = await _service.DeleteProductAsync(99);

        Assert.False(result);
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Product>()), Times.Never);
    }
}

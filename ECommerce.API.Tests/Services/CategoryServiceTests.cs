
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using ECommerce.API.Services;
using Moq;

namespace ECommerce.API.Tests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repositoryMock;
    private readonly CategoryService _categoryService;

    public CategoryServiceTests()
    {
        _repositoryMock = new Mock<ICategoryRepository>();
        _categoryService = new CategoryService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetAllCategoriesAsync_ReturnsAllCategories()
    {
        // Arrange
        var categories = new List<Category>
        {
            new Category { CategoryId = 1, CategoryName = "Electronics" },
            new Category { CategoryId = 2, CategoryName = "Clothing" }
        };

        _repositoryMock
            .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(categories);

        // Act
        var result = await _categoryService.GetAllCategoriesAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Electronics", result[0].CategoryName);
    }

    [Fact]
    public async Task GetCategoryByIdAsync_ReturnsCategory()
    {
        // Arrange
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        _repositoryMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(category);

        // Act
        var result = await _categoryService.GetCategoryByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task DeleteCategoryAsync_ReturnsFalse_WhenCategoryDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(repo => repo.GetByIdAsync(99))
            .ReturnsAsync((Category?)null);

        // Act
        var result = await _categoryService.DeleteCategoryAsync(99);

        // Assert
        Assert.False(result);

        _repositoryMock.Verify(
            repo => repo.DeleteAsync(It.IsAny<Category>()),
            Times.Never);
    }
}

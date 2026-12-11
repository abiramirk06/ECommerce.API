
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using ECommerce.API.Services;
using Moq;

namespace ECommerce.API.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _repositoryMock = new Mock<IUserRepository>();
        _userService = new UserService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetAllUsersAsync_ReturnsAllUsers()
    {
        // Arrange
        var users = new List<User>
        {
            new User
            {
                UserId = 1,
                Name = "Arun",
                Email = "arun@gmail.com",
                Role = "Customer",
                IsActive = true
            },
            new User
            {
                UserId = 2,
                Name = "Priya",
                Email = "priya@gmail.com",
                Role = "Customer",
                IsActive = true
            }
        };

        _repositoryMock
            .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(users);

        // Act
        var result = await _userService.GetAllUsersAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Arun", result[0].Name);
    }

    [Fact]
    public async Task GetUserByIdAsync_ReturnsUser()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            Name = "Arun",
            Email = "arun@gmail.com"
        };

        _repositoryMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetUserByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Arun", result.Name);
    }

    [Fact]
    public async Task UpdateUserAsync_ReturnsFalse_WhenUserDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(repo => repo.GetByIdAsync(99))
            .ReturnsAsync((User?)null);

        var updatedUser = new User
        {
            Name = "New Name",
            Email = "new@gmail.com"
        };

        // Act
        var result = await _userService.UpdateUserAsync(99, updatedUser);

        // Assert
        Assert.False(result);

        _repositoryMock.Verify(
            repo => repo.UpdateAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_ReturnsFalse_WhenUserDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(repo => repo.GetByIdAsync(99))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.DeleteUserAsync(99);

        // Assert
        Assert.False(result);

        _repositoryMock.Verify(
            repo => repo.DeleteAsync(It.IsAny<User>()),
            Times.Never);
    }
}


using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserController(
        IUserService userService,
        IPasswordHasher<User> passwordHasher)
    {
        _userService = userService;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllUsersAsync();

        var response = users.Select(user => new UserResponseDto
        {
            UserId = user.UserId,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            IsActive = user.IsActive
        }).ToList();

        return Ok(ApiResponseHelper.Success(
            response, "Users retrieved successfully"));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);

        if (user == null)
            return NotFound(ApiResponseHelper.Failure<UserResponseDto>(
                "User not found"));

        var response = new UserResponseDto
        {
            UserId = user.UserId,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            IsActive = user.IsActive
        };

        return Ok(ApiResponseHelper.Success(
            response, "User retrieved successfully"));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        var existingUser = await _userService.GetUserByEmailAsync(dto.Email);

        if (existingUser != null)
            return Conflict(ApiResponseHelper.Failure<UserResponseDto>(
                "Email already registered"));

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Role = "Customer",
            IsActive = true
        };

        user.PasswordHash =
            _passwordHasher.HashPassword(user, dto.Password);

        var created = await _userService.CreateUserAsync(user);

        var response = new UserResponseDto
        {
            UserId = created.UserId,
            Name = created.Name,
            Email = created.Email,
            Role = created.Role,
            IsActive = created.IsActive
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.UserId },
            ApiResponseHelper.Success(
                response, "User created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateUserDto dto)
    {
        var existingUser = await _userService.GetUserByIdAsync(id);

        if (existingUser == null)
            return NotFound(ApiResponseHelper.Failure<object>(
                "User not found"));

        var emailUser = await _userService.GetUserByEmailAsync(dto.Email);

        if (emailUser != null && emailUser.UserId != id)
            return Conflict(ApiResponseHelper.Failure<object>(
                "Email already registered"));

        existingUser.Name = dto.Name;
        existingUser.Email = dto.Email;

        var updated = await _userService.UpdateUserAsync(id, existingUser);

        if (!updated)
            return NotFound(ApiResponseHelper.Failure<object>(
                "User not found"));

        return Ok(ApiResponseHelper.Success<object>(
            null, "User updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _userService.DeleteUserAsync(id);

        if (!deleted)
            return NotFound(ApiResponseHelper.Failure<object>(
                "User not found"));

        return Ok(ApiResponseHelper.Success<object>(
            null, "User deleted successfully"));
    }
}

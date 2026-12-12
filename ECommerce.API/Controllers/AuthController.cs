
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _configuration;

    public AuthController(
        IUserService userService,
        IPasswordHasher<User> passwordHasher,
        IJwtService jwtService,
        IConfiguration configuration)
    {
        _userService = userService;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(CreateUserDto dto)
    {
        var existingUser =
            await _userService.GetUserByEmailAsync(dto.Email);

        if (existingUser != null)
        {
            return Conflict(ApiResponseHelper.Failure<UserResponseDto>(
                "Email already registered"));
        }

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email.Trim().ToLowerInvariant(),
            Role = "Customer",
            IsActive = true
        };

        user.PasswordHash =
            _passwordHasher.HashPassword(user, dto.Password);

        var createdUser =
            await _userService.CreateUserAsync(user);

        var response = new UserResponseDto
        {
            UserId = createdUser.UserId,
            Name = createdUser.Name,
            Email = createdUser.Email,
            Role = createdUser.Role,
            IsActive = createdUser.IsActive
        };

        return StatusCode(201,
            ApiResponseHelper.Success(
                response, "Registration successful"));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userService.GetUserByEmailAsync(
            dto.Email.Trim().ToLowerInvariant());

        if (user == null)
        {
            return Unauthorized(
                ApiResponseHelper.Failure<LoginResponseDto>(
                    "Invalid email or password"));
        }

        if (!user.IsActive)
        {
            return Unauthorized(
                ApiResponseHelper.Failure<LoginResponseDto>(
                    "Your account is inactive"));
        }

        var verificationResult =
            _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, dto.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return Unauthorized(
                ApiResponseHelper.Failure<LoginResponseDto>(
                    "Invalid email or password"));
        }

        if (verificationResult ==
            PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash =
                _passwordHasher.HashPassword(user, dto.Password);

            await _userService.UpdateUserAsync(user.UserId, user);
        }

        var token = _jwtService.GenerateToken(user);

        var expiryMinutes =
            _configuration.GetValue<int>("Jwt:ExpiryMinutes");

        var response = new LoginResponseDto
        {
            Token = token,
            TokenType = "Bearer",
            ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes),
            User = new UserResponseDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive
            }
        };

        return Ok(ApiResponseHelper.Success(
            response, "Login successful"));
    }
}

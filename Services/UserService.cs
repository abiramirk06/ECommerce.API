
using ECommerce.API.Models;
using ECommerce.API.Repositories;

namespace ECommerce.API.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _repository.GetByEmailAsync(email);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        return await _repository.AddAsync(user);
    }

    public async Task<bool> UpdateUserAsync(int id, User user)
    {
        var existing = await _repository.GetByIdAsync(id);

        if (existing == null)
            return false;

        existing.Name = user.Name;
        existing.Email = user.Email;
        existing.Role = user.Role;
        existing.IsActive = user.IsActive;

        await _repository.UpdateAsync(existing);
        return true;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);

        if (existing == null)
            return false;

        await _repository.DeleteAsync(existing);
        return true;
    }
}

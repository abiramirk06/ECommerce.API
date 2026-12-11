
using ECommerce.API.Models;

namespace ECommerce.API.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task<Category> AddAsync(Category category);

    Task UpdateAsync(Category category);

    Task DeleteAsync(Category category);

    Task<bool> ExistsByNameAsync(string categoryName, int? excludeCategoryId = null);
}


using ECommerce.API.Models;
using ECommerce.API.Repositories;

namespace ECommerce.API.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        bool categoryExists = await _repository.CategoryExistsAsync(product.CategoryId);

        if (!categoryExists)
            throw new InvalidOperationException("The selected category does not exist.");

        return await _repository.AddAsync(product);
    }

    public async Task<bool> UpdateProductAsync(int id, Product product)
    {
        var existingProduct = await _repository.GetByIdAsync(id);

        if (existingProduct == null)
            return false;

        bool categoryExists = await _repository.CategoryExistsAsync(product.CategoryId);

        if (!categoryExists)
            throw new InvalidOperationException("The selected category does not exist.");

        existingProduct.ProductName = product.ProductName;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.CategoryId = product.CategoryId;

        await _repository.UpdateAsync(existingProduct);

        return true;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);

        if (existing == null)
            return false;

        await _repository.DeleteAsync(existing);
        return true;
    }


}

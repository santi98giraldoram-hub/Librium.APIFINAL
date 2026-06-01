using Microsoft.Extensions.Logging;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Repositories;
using Librium.Domain.Interfaces.Services;

namespace Librium.Domain.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ICategoryRepository categoryRepository, ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _logger             = logger;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
        => await _categoryRepository.GetAllAsync();

    public async Task<Category?> GetByIdAsync(int id)
        => await _categoryRepository.GetByIdAsync(id);

    public async Task<Category> CreateAsync(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
            throw new InvalidOperationException("El nombre de la categoría es requerido.");

        if (await _categoryRepository.ExistsByNameAsync(category.Name))
            throw new InvalidOperationException($"Ya existe una categoría con el nombre '{category.Name}'.");

        _logger.LogInformation("Creando categoría: {Name}", category.Name);
        return await _categoryRepository.CreateAsync(category);
    }

    public async Task UpdateAsync(int id, Category category)
    {
        if (!await _categoryRepository.ExistsAsync(id))
            throw new KeyNotFoundException($"No se encontró la categoría con ID {id}.");

        if (string.IsNullOrWhiteSpace(category.Name))
            throw new InvalidOperationException("El nombre de la categoría es requerido.");

        if (await _categoryRepository.ExistsByNameExcludingIdAsync(category.Name, id))
            throw new InvalidOperationException($"Ya existe otra categoría con el nombre '{category.Name}'.");

        await _categoryRepository.UpdateAsync(id, category);
    }

    public async Task DeleteAsync(int id)
    {
        if (!await _categoryRepository.ExistsAsync(id))
            throw new KeyNotFoundException($"No se encontró la categoría con ID {id}.");

        await _categoryRepository.DeleteAsync(id);
    }
}

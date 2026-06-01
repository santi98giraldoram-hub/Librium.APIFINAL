using Microsoft.EntityFrameworkCore;
using Librium.DataAcces.Context;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Repositories;

namespace Librium.DataAcces.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(LibriumDbContext context) : base(context) { }

    public async Task<bool> ExistsByNameAsync(string name)
        => await _dbSet.AnyAsync(c => c.Name.ToLower() == name.ToLower());

    public async Task<bool> ExistsByNameExcludingIdAsync(string name, int excludeId)
        => await _dbSet.AnyAsync(c => c.Name.ToLower() == name.ToLower() && c.Id != excludeId);
}

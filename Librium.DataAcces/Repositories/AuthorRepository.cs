using Microsoft.EntityFrameworkCore;
using Librium.DataAcces.Context;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Repositories;

namespace Librium.DataAcces.Repositories;

public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
{
    public AuthorRepository(LibriumDbContext context) : base(context) { }

    public async Task<bool> ExistsByNameAsync(string firstName, string lastName)
        => await _dbSet.AnyAsync(a =>
            a.FirstName.ToLower() == firstName.ToLower() &&
            a.LastName.ToLower()  == lastName.ToLower());

    public async Task<bool> ExistsByNameExcludingIdAsync(string firstName, string lastName, int excludeId)
        => await _dbSet.AnyAsync(a =>
            a.FirstName.ToLower() == firstName.ToLower() &&
            a.LastName.ToLower()  == lastName.ToLower()  &&
            a.Id != excludeId);

    public async Task<IEnumerable<Author>> GetWithBooksAsync()
        => await _dbSet
            .Include(a => a.Books).ThenInclude(b => b.Category)
            .ToListAsync();
}

using Microsoft.EntityFrameworkCore;
using Librium.DataAcces.Context;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Repositories;

namespace Librium.DataAcces.Repositories;

public class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(LibriumDbContext context) : base(context) { }

    public async Task<bool> ExistsByISBNAsync(string isbn)
        => await _dbSet.AnyAsync(b => b.ISBN == isbn);

    public async Task<bool> ExistsByISBNExcludingIdAsync(string isbn, int excludeId)
        => await _dbSet.AnyAsync(b => b.ISBN == isbn && b.Id != excludeId);

    public async Task<IEnumerable<Book>> GetByCategoryAsync(int categoryId)
        => await _dbSet
            .Where(b => b.CategoryId == categoryId)
            .Include(b => b.Author)
            .Include(b => b.Category)
            .ToListAsync();

    public async Task<IEnumerable<Book>> GetByAuthorAsync(int authorId)
        => await _dbSet
            .Where(b => b.AuthorId == authorId)
            .Include(b => b.Author)
            .Include(b => b.Category)
            .ToListAsync();

    public async Task<Book?> GetWithDetailsAsync(int id)
        => await _dbSet
            .Include(b => b.Author)
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);
}

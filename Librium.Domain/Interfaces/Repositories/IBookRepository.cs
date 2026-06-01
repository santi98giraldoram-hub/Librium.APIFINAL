using Librium.Domain.Entities;

namespace Librium.Domain.Interfaces.Repositories;

public interface IBookRepository : IGenericRepository<Book>
{
    Task<bool> ExistsByISBNAsync(string isbn);
    Task<bool> ExistsByISBNExcludingIdAsync(string isbn, int excludeId);
    Task<IEnumerable<Book>> GetByCategoryAsync(int categoryId);
    Task<IEnumerable<Book>> GetByAuthorAsync(int authorId);
    Task<Book?> GetWithDetailsAsync(int id);
}

using Librium.Domain.Entities;

namespace Librium.Domain.Interfaces.Services;

public interface IAuthorService
{
    Task<IEnumerable<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(int id);
    Task<IEnumerable<Author>> GetWithBooksAsync();
    Task<Author> CreateAsync(Author author);
    Task UpdateAsync(int id, Author author);
    Task DeleteAsync(int id);
}

using Librium.Domain.Entities;

namespace Librium.Domain.Interfaces.Repositories;

public interface IAuthorRepository : IGenericRepository<Author>
{
    Task<bool> ExistsByNameAsync(string firstName, string lastName);
    Task<bool> ExistsByNameExcludingIdAsync(string firstName, string lastName, int excludeId);
    Task<IEnumerable<Author>> GetWithBooksAsync();
}

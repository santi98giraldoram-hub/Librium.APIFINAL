using Librium.Domain.Entities;

namespace Librium.Domain.Interfaces.Repositories;

public interface IMemberRepository : IGenericRepository<Member>
{
    Task<bool> ExistsByEmailAsync(string email);
    Task<bool> ExistsByEmailExcludingIdAsync(string email, int excludeId);
    Task<bool> ExistsByCodeAsync(string memberCode);
    Task<Member?> GetByCodeAsync(string memberCode);
}

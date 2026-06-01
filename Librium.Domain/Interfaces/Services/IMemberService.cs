using Librium.Domain.Entities;

namespace Librium.Domain.Interfaces.Services;

public interface IMemberService
{
    Task<IEnumerable<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
    Task<Member?> GetByCodeAsync(string memberCode);
    Task<Member> CreateAsync(Member member);
    Task UpdateAsync(int id, Member member);
    Task DeleteAsync(int id);
}

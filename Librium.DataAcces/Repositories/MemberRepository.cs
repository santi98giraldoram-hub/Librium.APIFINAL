using Microsoft.EntityFrameworkCore;
using Librium.DataAcces.Context;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Repositories;

namespace Librium.DataAcces.Repositories;

public class MemberRepository : GenericRepository<Member>, IMemberRepository
{
    public MemberRepository(LibriumDbContext context) : base(context) { }

    public async Task<bool> ExistsByEmailAsync(string email)
        => await _dbSet.AnyAsync(m => m.Email.ToLower() == email.ToLower());

    public async Task<bool> ExistsByEmailExcludingIdAsync(string email, int excludeId)
        => await _dbSet.AnyAsync(m => m.Email.ToLower() == email.ToLower() && m.Id != excludeId);

    public async Task<bool> ExistsByCodeAsync(string memberCode)
        => await _dbSet.AnyAsync(m => m.MemberCode == memberCode);

    public async Task<Member?> GetByCodeAsync(string memberCode)
        => await _dbSet.FirstOrDefaultAsync(m => m.MemberCode == memberCode);
}

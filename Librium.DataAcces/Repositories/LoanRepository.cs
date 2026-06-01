using Microsoft.EntityFrameworkCore;
using Librium.DataAcces.Context;
using Librium.Domain.Entities;
using Librium.Domain.Enums;
using Librium.Domain.Interfaces.Repositories;

namespace Librium.DataAcces.Repositories;

public class LoanRepository : GenericRepository<Loan>, ILoanRepository
{
    public LoanRepository(LibriumDbContext context) : base(context) { }

    public async Task<IEnumerable<Loan>> GetByMemberIdAsync(int memberId)
        => await _dbSet
            .Where(l => l.MemberId == memberId)
            .Include(l => l.Book).ThenInclude(b => b.Author)
            .Include(l => l.Member)
            .OrderByDescending(l => l.LoanDate)
            .ToListAsync();

    public async Task<IEnumerable<Loan>> GetByBookIdAsync(int bookId)
        => await _dbSet
            .Where(l => l.BookId == bookId)
            .Include(l => l.Member)
            .Include(l => l.Book)
            .OrderByDescending(l => l.LoanDate)
            .ToListAsync();

    public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
        => await _dbSet
            .Where(l => l.Status == LoanStatus.Active)
            .Include(l => l.Book).ThenInclude(b => b.Author)
            .Include(l => l.Member)
            .ToListAsync();

    public async Task<IEnumerable<Loan>> GetOverdueLoansAsync()
        => await _dbSet
            .Where(l => l.Status == LoanStatus.Active && l.DueDate < DateTime.UtcNow)
            .Include(l => l.Book).ThenInclude(b => b.Author)
            .Include(l => l.Member)
            .ToListAsync();

    public async Task<Loan?> GetWithDetailsAsync(int id)
        => await _dbSet
            .Include(l => l.Book).ThenInclude(b => b.Author)
            .Include(l => l.Book).ThenInclude(b => b.Category)
            .Include(l => l.Member)
            .FirstOrDefaultAsync(l => l.Id == id);

    public async Task<bool> HasActiveLoanAsync(int memberId, int bookId)
        => await _dbSet.AnyAsync(l =>
            l.MemberId == memberId &&
            l.BookId   == bookId   &&
            l.Status   == LoanStatus.Active);
}

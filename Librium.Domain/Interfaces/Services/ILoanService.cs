using Librium.Domain.Entities;

namespace Librium.Domain.Interfaces.Services;

public interface ILoanService
{
    Task<IEnumerable<Loan>> GetAllAsync();
    Task<Loan?> GetByIdAsync(int id);
    Task<IEnumerable<Loan>> GetByMemberAsync(int memberId);
    Task<IEnumerable<Loan>> GetActiveLoansAsync();
    Task<IEnumerable<Loan>> GetOverdueLoansAsync();
    Task<Loan> CreateAsync(Loan loan);
    Task ReturnBookAsync(int loanId);
    Task DeleteAsync(int id);
}

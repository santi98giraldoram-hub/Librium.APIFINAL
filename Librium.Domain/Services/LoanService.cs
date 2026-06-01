using Microsoft.Extensions.Logging;
using Librium.Domain.Entities;
using Librium.Domain.Enums;
using Librium.Domain.Interfaces.Repositories;
using Librium.Domain.Interfaces.Services;

namespace Librium.Domain.Services;

public class LoanService : ILoanService
{
    private const int     LoanDays   = 14;
    private const decimal FinePerDay = 500m;

    private readonly ILoanRepository   _loanRepository;
    private readonly IBookRepository   _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly ILogger<LoanService> _logger;

    public LoanService(
        ILoanRepository loanRepository,
        IBookRepository bookRepository,
        IMemberRepository memberRepository,
        ILogger<LoanService> logger)
    {
        _loanRepository   = loanRepository;
        _bookRepository   = bookRepository;
        _memberRepository = memberRepository;
        _logger           = logger;
    }

    public async Task<IEnumerable<Loan>> GetAllAsync()
        => await _loanRepository.GetAllAsync();

    public async Task<Loan?> GetByIdAsync(int id)
        => await _loanRepository.GetWithDetailsAsync(id);

    public async Task<IEnumerable<Loan>> GetByMemberAsync(int memberId)
        => await _loanRepository.GetByMemberIdAsync(memberId);

    public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
        => await _loanRepository.GetActiveLoansAsync();

    public async Task<IEnumerable<Loan>> GetOverdueLoansAsync()
        => await _loanRepository.GetOverdueLoansAsync();

    public async Task<Loan> CreateAsync(Loan loan)
    {
        var member = await _memberRepository.GetByIdAsync(loan.MemberId);
        if (member == null)
            throw new KeyNotFoundException($"No se encontró el miembro con ID {loan.MemberId}.");
        if (!member.IsActive)
            throw new InvalidOperationException($"El miembro con ID {loan.MemberId} no está activo.");

        var book = await _bookRepository.GetByIdAsync(loan.BookId);
        if (book == null)
            throw new KeyNotFoundException($"No se encontró el libro con ID {loan.BookId}.");
        if (book.AvailableCopies <= 0)
            throw new InvalidOperationException($"No hay copias disponibles del libro '{book.Title}'.");

        if (await _loanRepository.HasActiveLoanAsync(loan.MemberId, loan.BookId))
            throw new InvalidOperationException(
                $"El miembro ya tiene un préstamo activo del libro '{book.Title}'.");

        loan.LoanDate   = DateTime.UtcNow;
        loan.DueDate    = DateTime.UtcNow.AddDays(LoanDays);
        loan.Status     = LoanStatus.Active;
        loan.FineAmount = 0;

        book.AvailableCopies--;
        if (book.AvailableCopies == 0)
            book.Status = BookStatus.Borrowed;
        await _bookRepository.UpdateAsync(book.Id, book);

        _logger.LogInformation("Préstamo creado: miembro {MemberId} → libro {BookId}", loan.MemberId, loan.BookId);
        return await _loanRepository.CreateAsync(loan);
    }

    public async Task ReturnBookAsync(int loanId)
    {
        var loan = await _loanRepository.GetWithDetailsAsync(loanId);
        if (loan == null)
            throw new KeyNotFoundException($"No se encontró el préstamo con ID {loanId}.");
        if (loan.Status == LoanStatus.Returned)
            throw new InvalidOperationException("Este préstamo ya fue devuelto.");

        loan.ReturnDate = DateTime.UtcNow;
        loan.Status     = LoanStatus.Returned;

        if (loan.ReturnDate > loan.DueDate)
        {
            var overdueDays = (int)(loan.ReturnDate.Value - loan.DueDate).TotalDays;
            loan.FineAmount = overdueDays * FinePerDay;
            _logger.LogWarning("Préstamo {Id} devuelto con {Days} día(s) de retraso. Multa: {Fine}", loanId, overdueDays, loan.FineAmount);
        }

        var book = await _bookRepository.GetByIdAsync(loan.BookId);
        if (book != null)
        {
            book.AvailableCopies = Math.Min(book.AvailableCopies + 1, book.TotalCopies);
            book.Status = book.AvailableCopies > 0 ? BookStatus.Available : BookStatus.Borrowed;
            await _bookRepository.UpdateAsync(book.Id, book);
        }

        await _loanRepository.UpdateAsync(loanId, loan);
        _logger.LogInformation("Préstamo {Id} devuelto correctamente", loanId);
    }

    public async Task DeleteAsync(int id)
    {
        if (!await _loanRepository.ExistsAsync(id))
            throw new KeyNotFoundException($"No se encontró el préstamo con ID {id}.");

        await _loanRepository.DeleteAsync(id);
    }
}

using Librium.Domain.Enums;

namespace Librium.Domain.Entities;

public class Loan : AuditBase
{
    public int        BookId     { get; set; }
    public int        MemberId   { get; set; }
    public DateTime   LoanDate   { get; set; } = DateTime.UtcNow;
    public DateTime   DueDate    { get; set; }
    public DateTime?  ReturnDate { get; set; }
    public LoanStatus Status     { get; set; } = LoanStatus.Active;
    public decimal    FineAmount { get; set; } = 0;

    public Book   Book   { get; set; } = null!;
    public Member Member { get; set; } = null!;
}

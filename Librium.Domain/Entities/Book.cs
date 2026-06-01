using Librium.Domain.Enums;

namespace Librium.Domain.Entities;

public class Book : AuditBase
{
    public string     Title           { get; set; } = string.Empty;
    public string     ISBN            { get; set; } = string.Empty;
    public int        PublishedYear   { get; set; }
    public int        TotalCopies     { get; set; }
    public int        AvailableCopies { get; set; }
    public BookStatus Status          { get; set; } = BookStatus.Available;

    public int AuthorId   { get; set; }
    public int CategoryId { get; set; }

    public Author   Author   { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}

namespace Librium.Domain.Entities;

public class Member : AuditBase
{
    public string  FirstName  { get; set; } = string.Empty;
    public string  LastName   { get; set; } = string.Empty;
    public string  Email      { get; set; } = string.Empty;
    public string? Phone      { get; set; }
    public string  MemberCode { get; set; } = string.Empty;
    public bool    IsActive   { get; set; } = true;

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}

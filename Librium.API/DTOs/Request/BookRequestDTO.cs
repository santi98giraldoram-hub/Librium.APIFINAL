using Librium.Domain.Enums;

namespace Librium.API.DTOs.Request;

public class BookRequestDTO
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public int TotalCopies { get; set; }
    public BookStatus Status { get; set; } = BookStatus.Available;
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
}
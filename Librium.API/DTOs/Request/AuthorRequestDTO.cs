using Librium.Domain.Enums;

namespace Librium.API.DTOs.Request;

public class AuthorRequestDTO
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Nationality { get; set; }
    public string? Biography { get; set; }
}
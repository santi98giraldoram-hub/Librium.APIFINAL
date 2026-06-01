namespace Librium.API.DTOs.Request;

public class MemberRequestDTO
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? MemberCode { get; set; }
    public bool IsActive { get; set; } = true;
}
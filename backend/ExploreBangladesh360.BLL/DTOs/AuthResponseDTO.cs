namespace ExploreBangladesh360.BLL.DTOs;

public class AuthResponseDTO
{
    public string UserId { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = new();

    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
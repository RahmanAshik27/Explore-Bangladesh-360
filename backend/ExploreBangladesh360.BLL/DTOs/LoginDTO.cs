using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs;

public class LoginDTO
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
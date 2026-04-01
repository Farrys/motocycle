using System.ComponentModel.DataAnnotations;

namespace MotoVektor.Models;

public class RegisterViewModel
{
    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6), MaxLength(50)]
    public string Password { get; set; } = string.Empty;

    [Phone]
    public string? Phone { get; set; }
}

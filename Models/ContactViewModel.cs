using System.ComponentModel.DataAnnotations;

namespace MotoVektor.Models;

public class ContactViewModel
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(10), MaxLength(1000)]
    public string Message { get; set; } = string.Empty;
}

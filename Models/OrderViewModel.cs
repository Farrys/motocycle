using System.ComponentModel.DataAnnotations;

namespace MotoVektor.Models;

public class OrderViewModel
{
    [Required]
    public string MotorcycleSlug { get; set; } = string.Empty;

    [Required]
    public string MotorcycleTitle { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PaymentType { get; set; } = "credit";

    [Required]
    public string DeliveryType { get; set; } = "pickup";

    [MaxLength(80)]
    public string? City { get; set; }

    public decimal CalculatedPrice { get; set; }
}

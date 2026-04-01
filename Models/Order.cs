using System.ComponentModel.DataAnnotations;

namespace MotoVektor.Models;

public class Order
{
    [Key]
    public int Id { get; set; }

    public int? UserAccountId { get; set; }

    [Required, MaxLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string MotorcycleSlug { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string MotorcycleTitle { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string PaymentType { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string DeliveryType { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? City { get; set; }

    public decimal FinalPrice { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

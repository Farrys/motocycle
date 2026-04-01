namespace MotoVektor.Services;

public class PricingService
{
    public decimal CalculateCreditMonthlyPayment(decimal totalPrice, int months, decimal initialPayment)
    {
        var remaining = Math.Max(totalPrice - initialPayment, 0);
        var coefficient = months switch
        {
            12 => 1.06m,
            24 => 1.11m,
            36 => 1.17m,
            _ => 1.12m
        };

        return months == 0 ? 0 : Math.Round((remaining * coefficient) / months, 2);
    }
}

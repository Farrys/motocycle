namespace MotoVektor.Models;

public interface IPricedItem
{
    decimal BasePrice { get; }
    decimal GetFinalPrice();
}

namespace MotoVektor.Models;

public sealed class NakedMotorcycle : MotorcycleBase
{
    public NakedMotorcycle(
        string slug,
        string brand,
        string model,
        int year,
        int engineVolume,
        int horsepower,
        decimal basePrice,
        string imagePath,
        string imageCredit,
        string imageSourceUrl,
        string shortDescription,
        string longDescription)
        : base(slug, brand, model, MotorcycleCategory.Naked, year, engineVolume, horsepower, basePrice, imagePath, imageCredit, imageSourceUrl, shortDescription, longDescription)
    {
    }

    public override decimal GetFinalPrice() => BasePrice * 1.02m;

    public override string GetPositioningNote() =>
        "Универсальная городская модель с акцентом на повседневную эксплуатацию.";
}

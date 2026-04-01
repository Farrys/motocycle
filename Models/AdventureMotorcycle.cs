namespace MotoVektor.Models;

public sealed class AdventureMotorcycle : MotorcycleBase
{
    public AdventureMotorcycle(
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
        : base(slug, brand, model, MotorcycleCategory.Adventure, year, engineVolume, horsepower, basePrice, imagePath, imageCredit, imageSourceUrl, shortDescription, longDescription)
    {
    }

    public override decimal GetFinalPrice() => BasePrice * 1.08m;

    public override string GetPositioningNote() =>
        "Туристический и внедорожный сценарий использования с повышенной универсальностью.";
}

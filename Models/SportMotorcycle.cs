namespace MotoVektor.Models;

public sealed class SportMotorcycle : MotorcycleBase
{
    public SportMotorcycle(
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
        : base(slug, brand, model, MotorcycleCategory.Sport, year, engineVolume, horsepower, basePrice, imagePath, imageCredit, imageSourceUrl, shortDescription, longDescription)
    {
    }

    public override decimal GetFinalPrice() => BasePrice * 1.05m;

    public override string GetPositioningNote() =>
        "Спортивная модель для динамичной езды и эмоционального пользовательского сценария.";
}

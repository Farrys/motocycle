namespace MotoVektor.Models;

public abstract class MotorcycleBase : IPricedItem
{
    protected MotorcycleBase(
        string slug,
        string brand,
        string model,
        MotorcycleCategory category,
        int year,
        int engineVolume,
        int horsepower,
        decimal basePrice,
        string imagePath,
        string imageCredit,
        string imageSourceUrl,
        string shortDescription,
        string longDescription)
    {
        Slug = slug;
        Brand = brand;
        Model = model;
        Category = category;
        Year = year;
        EngineVolume = engineVolume;
        Horsepower = horsepower;
        BasePrice = basePrice;
        ImagePath = imagePath;
        ImageCredit = imageCredit;
        ImageSourceUrl = imageSourceUrl;
        ShortDescription = shortDescription;
        LongDescription = longDescription;
    }

    public string Slug { get; protected set; }
    public string Brand { get; protected set; }
    public string Model { get; protected set; }
    public MotorcycleCategory Category { get; protected set; }
    public int Year { get; protected set; }
    public int EngineVolume { get; protected set; }
    public int Horsepower { get; protected set; }
    public decimal BasePrice { get; protected set; }
    public string ImagePath { get; protected set; }
    public string ImageCredit { get; protected set; }
    public string ImageSourceUrl { get; protected set; }
    public string ShortDescription { get; protected set; }
    public string LongDescription { get; protected set; }

    public abstract decimal GetFinalPrice();
    public abstract string GetPositioningNote();
}

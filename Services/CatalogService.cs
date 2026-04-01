using MotoVektor.Models;

namespace MotoVektor.Services;

public class CatalogService
{
    private readonly IReadOnlyCollection<MotorcycleBase> _motorcycles;

    public CatalogService()
    {
        _motorcycles = new List<MotorcycleBase>
        {
            new SportMotorcycle(
                "yamaha-r7",
                "Yamaha",
                "R7",
                2024,
                689,
                73,
                1299000m,
                "/images/yamaha-r7.jpg",
                "Chanokchon / Wikimedia Commons",
                "https://commons.wikimedia.org/wiki/File:2021_Yamaha_YZF-R7.jpg",
                "Легкий спортивный мотоцикл для города и трека.",
                "Yamaha R7 сочетает агрессивную посадку, предсказуемую управляемость и понятную эргономику для быстрых городских поездок и любительских трек-дней."),

            new NakedMotorcycle(
                "kawasaki-z900",
                "Kawasaki",
                "Z900",
                2024,
                948,
                125,
                1390000m,
                "/images/kawasaki-z900.jpg",
                "T.doi.z900 / Wikimedia Commons",
                "https://commons.wikimedia.org/wiki/File:KawasakiZ900.jpg",
                "Мощный нейкед с выразительным дизайном.",
                "Kawasaki Z900 ориентирован на активную повседневную эксплуатацию, имеет мощный рядный двигатель и комфортную посадку для смешанного режима движения."),

            new AdventureMotorcycle(
                "bmw-f900gs",
                "BMW",
                "F 900 GS",
                2024,
                895,
                105,
                1699000m,
                "/images/bmw-f900gs.jpg",
                "Wikisympathisant / Wikimedia Commons",
                "https://commons.wikimedia.org/wiki/File:BMW_F900_GS_left_2024-06.jpg",
                "Туристический эндуро для дальних маршрутов.",
                "BMW F 900 GS подходит для асфальта и легкого бездорожья, отличается увеличенным ходом подвески и расширенными возможностями для путешествий.")
        };
    }

    public IReadOnlyCollection<MotorcycleBase> GetAll() => _motorcycles;

    public MotorcycleBase? GetBySlug(string slug) =>
        _motorcycles.FirstOrDefault(x => x.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyCollection<MotorcycleBase> GetFeatured() => _motorcycles.Take(3).ToList();
}

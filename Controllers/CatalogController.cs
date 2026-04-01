using Microsoft.AspNetCore.Mvc;
using MotoVektor.Data;
using MotoVektor.Models;
using MotoVektor.Services;

namespace MotoVektor.Controllers;

public class CatalogController : Controller
{
    private readonly CatalogService _catalogService;
    private readonly ApplicationDbContext _db;

    public CatalogController(CatalogService catalogService, ApplicationDbContext db)
    {
        _catalogService = catalogService;
        _db = db;
    }

    public IActionResult Index()
    {
        return View(_catalogService.GetAll());
    }

    [Route("Catalog/Details/{id}")]
    public IActionResult Details(string id)
    {
        var motorcycle = _catalogService.GetBySlug(id);
        if (motorcycle is null)
        {
            return NotFound();
        }

        return View(BuildDetailsViewModel(motorcycle));
    }

    [HttpPost]
    [Route("Catalog/Details/{id}")]
    public IActionResult Details(string id, MotorcycleDetailsViewModel model)
    {
        var motorcycle = _catalogService.GetBySlug(id);
        if (motorcycle is null)
        {
            return NotFound();
        }

        model.Motorcycle = motorcycle;
        model.Order.MotorcycleSlug = motorcycle.Slug;
        model.Order.MotorcycleTitle = $"{motorcycle.Brand} {motorcycle.Model}";
        model.Order.CalculatedPrice = motorcycle.GetFinalPrice();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _db.Orders.Add(new Order
        {
            CustomerName = model.Order.CustomerName,
            Email = model.Order.Email,
            MotorcycleSlug = model.Order.MotorcycleSlug,
            MotorcycleTitle = model.Order.MotorcycleTitle,
            PaymentType = model.Order.PaymentType,
            DeliveryType = model.Order.DeliveryType,
            City = model.Order.City,
            FinalPrice = model.Order.CalculatedPrice
        });

        _db.SaveChanges();
        ViewBag.OrderSuccess = true;
        ModelState.Clear();
        return View(BuildDetailsViewModel(motorcycle));
    }

    private static MotorcycleDetailsViewModel BuildDetailsViewModel(MotorcycleBase motorcycle) =>
        new()
        {
            Motorcycle = motorcycle,
            Order = new OrderViewModel
            {
                MotorcycleSlug = motorcycle.Slug,
                MotorcycleTitle = $"{motorcycle.Brand} {motorcycle.Model}",
                CalculatedPrice = motorcycle.GetFinalPrice()
            }
        };
}

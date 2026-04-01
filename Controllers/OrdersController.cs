using Microsoft.AspNetCore.Mvc;
using MotoVektor.Data;
using MotoVektor.Models;
using MotoVektor.Services;

namespace MotoVektor.Controllers;

public class OrdersController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly CatalogService _catalogService;

    public OrdersController(ApplicationDbContext db, CatalogService catalogService)
    {
        _db = db;
        _catalogService = catalogService;
    }

    [HttpGet]
    public IActionResult Create(string slug)
    {
        var motorcycle = _catalogService.GetBySlug(slug);
        if (motorcycle is null)
        {
            return NotFound();
        }

        return View(new OrderViewModel
        {
            MotorcycleSlug = motorcycle.Slug,
            MotorcycleTitle = $"{motorcycle.Brand} {motorcycle.Model}",
            CalculatedPrice = motorcycle.GetFinalPrice()
        });
    }

    [HttpPost]
    public IActionResult Create(OrderViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _db.Orders.Add(new Order
        {
            CustomerName = model.CustomerName,
            Email = model.Email,
            MotorcycleSlug = model.MotorcycleSlug,
            MotorcycleTitle = model.MotorcycleTitle,
            PaymentType = model.PaymentType,
            DeliveryType = model.DeliveryType,
            City = model.City,
            FinalPrice = model.CalculatedPrice
        });

        _db.SaveChanges();
        ViewBag.Success = true;
        return View(model);
    }
}

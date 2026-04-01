using Microsoft.AspNetCore.Mvc;
using MotoVektor.Models;
using MotoVektor.Services;

namespace MotoVektor.Controllers;

public class HomeController : Controller
{
    private readonly CatalogService _catalogService;

    public HomeController(CatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public IActionResult Index()
    {
        return View(_catalogService.GetFeatured());
    }

    [HttpGet]
    public IActionResult Contacts()
    {
        return View(new ContactViewModel());
    }

    [HttpPost]
    public IActionResult Contacts(ContactViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ContactSuccess = false;
            return View(model);
        }

        ViewBag.ContactSuccess = true;
        ModelState.Clear();
        return View(new ContactViewModel());
    }
}

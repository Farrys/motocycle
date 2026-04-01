using Microsoft.AspNetCore.Mvc;
using MotoVektor.Services;

namespace MotoVektor.Controllers;

[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    private readonly CatalogService _catalogService;
    private readonly PricingService _pricingService;

    public ApiController(CatalogService catalogService, PricingService pricingService)
    {
        _catalogService = catalogService;
        _pricingService = pricingService;
    }

    [HttpGet("motorcycles/featured")]
    public IActionResult Featured()
    {
        var result = _catalogService.GetFeatured().Select(item => new
        {
            item.Slug,
            item.Brand,
            item.Model,
            Category = item.Category.ToString(),
            FinalPrice = item.GetFinalPrice(),
            item.ShortDescription
        });

        return Ok(result);
    }

    [HttpGet("motorcycles")]
    public IActionResult All()
    {
        var result = _catalogService.GetAll().Select(item => new
        {
            item.Slug,
            item.Brand,
            item.Model,
            Category = item.Category.ToString().ToLowerInvariant(),
            item.Year,
            item.EngineVolume,
            item.Horsepower,
            FinalPrice = item.GetFinalPrice(),
            item.ShortDescription,
            item.ImagePath,
            item.ImageCredit
        });

        return Ok(result);
    }

    [HttpGet("finance/calculate")]
    public IActionResult Calculate([FromQuery] decimal totalPrice, [FromQuery] int months, [FromQuery] decimal initialPayment)
    {
        var monthly = _pricingService.CalculateCreditMonthlyPayment(totalPrice, months, initialPayment);
        return Ok(new
        {
            monthly
        });
    }
}

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LunaShop.UI.Web.Models;
using LunaShop.Core.Abstracts.IServices;
using Microsoft.AspNetCore.Authorization;

namespace LunaShop.UI.Web.Controllers;

public class HomeController : Controller
{
    private readonly IStoreService storeService;
    private readonly ISalesService salesService;

    public HomeController(IStoreService storeService, ISalesService salesService)
    {
        this.storeService = storeService;
        this.salesService = salesService;
    }

    public IActionResult Index()
    {
        var products = storeService.GetProducts();
        return View(products);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> AddToCart(string productId, int qty = 1)
    {
        await salesService.AddToCartAsync(User, productId, qty);
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Cart()
    {
        return View(await salesService.GetCartAsync(User));
    }
}

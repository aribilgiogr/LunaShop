using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LunaShop.UI.Web.Models;
using LunaShop.Core.Abstracts.IServices;

namespace LunaShop.UI.Web.Controllers;

public class HomeController : Controller
{
    private readonly IStoreService storeService;

    public HomeController(IStoreService storeService)
    {
        this.storeService = storeService;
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
}

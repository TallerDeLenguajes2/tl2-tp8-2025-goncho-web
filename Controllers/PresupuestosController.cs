using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_goncho_web.Models;

namespace tl2_tp8_2025_goncho_web.Controllers;

public class PresupuestosController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public PresupuestosController(ILogger<HomeController> logger)
    {
        _logger = logger;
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

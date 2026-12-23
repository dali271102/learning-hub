using System.Diagnostics;
using LearnHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearnHub.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");
        if (!User.IsInRole("Admin")) return RedirectToAction("Index", "Progress");
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}


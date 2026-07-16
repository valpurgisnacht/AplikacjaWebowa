using Microsoft.AspNetCore.Mvc;

namespace AnkietyWebowe.Controllers;

public class StartController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult BrakDostepu()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Blad()
    {
        return View();
    }
}

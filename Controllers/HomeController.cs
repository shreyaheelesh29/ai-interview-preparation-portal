using Microsoft.AspNetCore.Mvc;

namespace AIInterviewPreparationPortal.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Error()
    {
        return View();
    }

    public IActionResult DatabaseSetup()
    {
        return View();
    }
}

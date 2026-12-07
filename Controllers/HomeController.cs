using Microsoft.AspNetCore.Mvc;

namespace GeriCare.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}

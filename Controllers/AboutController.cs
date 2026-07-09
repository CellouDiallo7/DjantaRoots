using Microsoft.AspNetCore.Mvc;

namespace DjantaRoots.Controllers;

public class AboutController : Controller
{
    public IActionResult Index() => View();
}

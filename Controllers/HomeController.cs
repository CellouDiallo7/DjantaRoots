using System.Diagnostics;
using DjantaRoots.Data;
using DjantaRoots.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DjantaRoots.Controllers;

public class HomeController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var featured = await context.Products
            .Where(p => p.IsActive && p.IsFeatured)
            .OrderBy(p => p.Id)
            .Take(3)
            .ToListAsync();

        return View(featured);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

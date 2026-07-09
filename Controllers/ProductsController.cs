using DjantaRoots.Data;
using DjantaRoots.Helpers;
using DjantaRoots.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DjantaRoots.Controllers;

public class ProductsController(ApplicationDbContext context, ISiteSettingsStore siteSettingsStore) : Controller
{
    public async Task<IActionResult> Index(string? q, string? category)
    {
        var query = context.Products.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(p =>
                p.Name.Contains(q) ||
                p.Description.Contains(q) ||
                p.Category.Contains(q));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category == category);
        }

        var products = await query.OrderBy(p => p.Category).ThenBy(p => p.Name).ToListAsync();
        var categories = await context.Products
            .Where(p => p.IsActive)
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        ViewBag.Search = q;
        ViewBag.Category = category;
        ViewBag.Categories = categories;

        return View(products);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        if (product is null)
        {
            return NotFound();
        }

        ViewBag.OrderLinks = OrderLinkViewModel.Create(siteSettingsStore.Get(), product.Name);
        return View(product);
    }
}

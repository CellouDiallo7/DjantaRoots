using System.Security.Claims;
using DjantaRoots.Data;
using DjantaRoots.Models;
using DjantaRoots.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DjantaRoots.Controllers;

public class AdminController(
    ApplicationDbContext context,
    IOptions<AdminSettings> adminSettings,
    ISiteSettingsStore siteSettingsStore,
    IWebHostEnvironment env) : Controller
{
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction(nameof(Dashboard));
        }

        return View(new AdminLoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        var settings = adminSettings.Value;
        if (model.Username != settings.Username || model.Password != settings.Password)
        {
            ModelState.AddModelError(string.Empty, "Identifiants incorrects.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, model.Username),
            new(ClaimTypes.Role, "Admin")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return RedirectToAction(nameof(Dashboard));
    }

    [Authorize]
    public async Task<IActionResult> Dashboard()
    {
        var model = new DashboardViewModel
        {
            TotalProducts = await context.Products.CountAsync(),
            ActiveProducts = await context.Products.CountAsync(p => p.IsActive),
            FeaturedProducts = await context.Products.CountAsync(p => p.IsFeatured),
            TotalMessages = await context.ContactMessages.CountAsync(),
            UnreadMessages = await context.ContactMessages.CountAsync(m => !m.IsRead),
            RecentProducts = await context.Products
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync(),
            RecentMessages = await context.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }

    [Authorize]
    public async Task<IActionResult> Products()
    {
        var products = await context.Products.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return View(products);
    }

    [Authorize]
    public IActionResult Create() => View(new ProductFormViewModel());

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var product = model.ToProduct();
        product.ImageUrl = await ResolveImageUrlAsync(model.ImageFile, model.ImageUrl);
        product.CreatedAt = DateTime.UtcNow;

        context.Products.Add(product);
        await context.SaveChangesAsync();
        TempData["Success"] = "Produit ajouté avec succès.";
        return RedirectToAction(nameof(Products));
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(ProductFormViewModel.From(product));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existing = await context.Products.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Name = model.Name.Trim();
        existing.Category = model.Category.Trim();
        existing.Description = model.Description.Trim();
        existing.Benefits = model.Benefits.Trim();
        existing.Ingredients = model.Ingredients.Trim();
        existing.Weight = model.Weight.Trim();
        existing.Price = model.Price;
        existing.IsActive = model.IsActive;
        existing.IsFeatured = model.IsFeatured;
        existing.ImageUrl = await ResolveImageUrlAsync(model.ImageFile, model.ImageUrl, existing.ImageUrl);

        await context.SaveChangesAsync();
        TempData["Success"] = "Produit mis à jour.";
        return RedirectToAction(nameof(Products));
    }

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product is not null)
        {
            context.Products.Remove(product);
            await context.SaveChangesAsync();
            TempData["Success"] = "Produit supprimé.";
        }

        return RedirectToAction(nameof(Products));
    }

    [Authorize]
    public IActionResult Settings()
    {
        return View(SiteSettingsViewModel.From(siteSettingsStore.Get()));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Settings(SiteSettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await siteSettingsStore.SaveAsync(model.ToSettings());
        TempData["Success"] = "Paramètres du site enregistrés.";
        return RedirectToAction(nameof(Settings));
    }

    [Authorize]
    public async Task<IActionResult> Messages()
    {
        var messages = await context.ContactMessages
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
        return View(messages);
    }

    [Authorize]
    public async Task<IActionResult> MessageDetails(int id)
    {
        var message = await context.ContactMessages.FindAsync(id);
        if (message is null)
        {
            return NotFound();
        }

        if (!message.IsRead)
        {
            message.IsRead = true;
            await context.SaveChangesAsync();
        }

        return View(message);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMessage(int id)
    {
        var message = await context.ContactMessages.FindAsync(id);
        if (message is not null)
        {
            context.ContactMessages.Remove(message);
            await context.SaveChangesAsync();
            TempData["Success"] = "Message supprimé.";
        }

        return RedirectToAction(nameof(Messages));
    }

    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private async Task<string> ResolveImageUrlAsync(IFormFile? file, string urlFromForm, string? fallback = null)
    {
        if (file is { Length: > 0 })
        {
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext))
            {
                ext = ".jpeg";
            }

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var dir = Path.Combine(env.WebRootPath, "images", "products");
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, fileName);
            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/images/products/{fileName}";
        }

        if (!string.IsNullOrWhiteSpace(urlFromForm))
        {
            return urlFromForm.Trim();
        }

        return fallback ?? "/images/products/collection.jpeg";
    }

    // Redirect old route
    [Authorize]
    public IActionResult Index() => RedirectToAction(nameof(Dashboard));
}

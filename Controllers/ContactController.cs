using DjantaRoots.Data;
using DjantaRoots.Models;
using DjantaRoots.Services;
using Microsoft.AspNetCore.Mvc;

namespace DjantaRoots.Controllers;

public class ContactController(ApplicationDbContext context, ISiteSettingsStore siteSettingsStore) : Controller
{
    public IActionResult Index()
    {
        ViewBag.Settings = siteSettingsStore.Get();
        return View(new ContactViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactViewModel model)
    {
        ViewBag.Settings = siteSettingsStore.Get();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        context.ContactMessages.Add(new ContactMessage
        {
            Name = model.Name,
            Email = model.Email,
            Subject = model.Subject,
            Message = model.Message
        });

        await context.SaveChangesAsync();
        TempData["Success"] = "Merci ! Votre message a bien été envoyé. Nous vous répondrons très bientôt.";
        return RedirectToAction(nameof(Index));
    }
}

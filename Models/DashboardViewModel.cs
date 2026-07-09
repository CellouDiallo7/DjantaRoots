using System.ComponentModel.DataAnnotations;

namespace DjantaRoots.Models;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int FeaturedProducts { get; set; }
    public int TotalMessages { get; set; }
    public int UnreadMessages { get; set; }
    public List<Product> RecentProducts { get; set; } = [];
    public List<ContactMessage> RecentMessages { get; set; } = [];
}

public class SiteSettingsViewModel
{
    [Required(ErrorMessage = "Le téléphone est requis.")]
    [Display(Name = "Téléphone")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est requis.")]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro WhatsApp est requis.")]
    [Display(Name = "WhatsApp (sans + ni espaces)")]
    public string WhatsApp { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Lien Facebook")]
    [Url(ErrorMessage = "URL Facebook invalide.")]
    public string FacebookUrl { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Lien Instagram")]
    [Url(ErrorMessage = "URL Instagram invalide.")]
    public string InstagramUrl { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Lien TikTok")]
    [Url(ErrorMessage = "URL TikTok invalide.")]
    public string TikTokUrl { get; set; } = string.Empty;

    public static SiteSettingsViewModel From(SiteSettings s) => new()
    {
        Phone = s.Phone,
        Email = s.Email,
        WhatsApp = s.WhatsApp,
        FacebookUrl = s.FacebookUrl,
        InstagramUrl = s.InstagramUrl,
        TikTokUrl = s.TikTokUrl
    };

    public SiteSettings ToSettings() => new()
    {
        Phone = Phone.Trim(),
        Email = Email.Trim(),
        WhatsApp = WhatsApp.Trim(),
        FacebookUrl = FacebookUrl.Trim(),
        InstagramUrl = InstagramUrl.Trim(),
        TikTokUrl = TikTokUrl.Trim()
    };
}

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est requis.")]
    [Display(Name = "Nom du produit")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La catégorie est requise.")]
    [Display(Name = "Catégorie")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est requise.")]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Bénéfices")]
    public string Benefits { get; set; } = string.Empty;

    [Display(Name = "Ingrédients")]
    public string Ingredients { get; set; } = string.Empty;

    [Display(Name = "Poids / Volume")]
    public string Weight { get; set; } = string.Empty;

    [Range(0, 9999)]
    [Display(Name = "Prix ($)")]
    public decimal Price { get; set; }

    [Display(Name = "URL de l'image")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Photo du produit")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Produit actif")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Mis en vedette (accueil)")]
    public bool IsFeatured { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public static ProductFormViewModel From(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Category = p.Category,
        Description = p.Description,
        Benefits = p.Benefits,
        Ingredients = p.Ingredients,
        Weight = p.Weight,
        Price = p.Price,
        ImageUrl = p.ImageUrl,
        IsActive = p.IsActive,
        IsFeatured = p.IsFeatured,
        CreatedAt = p.CreatedAt
    };

    public Product ToProduct() => new()
    {
        Id = Id,
        Name = Name.Trim(),
        Category = Category.Trim(),
        Description = Description.Trim(),
        Benefits = Benefits.Trim(),
        Ingredients = Ingredients.Trim(),
        Weight = Weight.Trim(),
        Price = Price,
        ImageUrl = ImageUrl.Trim(),
        IsActive = IsActive,
        IsFeatured = IsFeatured,
        CreatedAt = CreatedAt
    };
}

using System.ComponentModel.DataAnnotations;

namespace DjantaRoots.Models;

public class ContactViewModel
{
    [Required(ErrorMessage = "Votre nom est requis.")]
    [Display(Name = "Nom")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Votre email est requis.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le sujet est requis.")]
    [Display(Name = "Sujet")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le message est requis.")]
    [Display(Name = "Message")]
    public string Message { get; set; } = string.Empty;
}

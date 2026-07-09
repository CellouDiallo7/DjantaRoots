using DjantaRoots.Models;

namespace DjantaRoots.Helpers;

public static class OrderLinks
{
    public static string WhatsApp(string phone, string productName)
    {
        var message = Uri.EscapeDataString($"Bonjour, je souhaite commander : {productName}");
        return $"https://wa.me/{phone}?text={message}";
    }

    public static string Facebook(string url, string productName)
    {
        var message = Uri.EscapeDataString($"Bonjour, je souhaite commander : {productName}");
        return $"{url}?message={message}";
    }

    public static string Instagram(string url) => url;
    public static string TikTok(string url) => url;
}

public class OrderLinkViewModel
{
    public string WhatsAppUrl { get; set; } = string.Empty;
    public string FacebookUrl { get; set; } = string.Empty;
    public string InstagramUrl { get; set; } = string.Empty;
    public string TikTokUrl { get; set; } = string.Empty;

    public static OrderLinkViewModel Create(SiteSettings settings, string productName)
    {
        return new OrderLinkViewModel
        {
            WhatsAppUrl = OrderLinks.WhatsApp(settings.WhatsApp, productName),
            FacebookUrl = OrderLinks.Facebook(settings.FacebookUrl, productName),
            InstagramUrl = OrderLinks.Instagram(settings.InstagramUrl),
            TikTokUrl = OrderLinks.TikTok(settings.TikTokUrl)
        };
    }
}

using System.Text.Json;
using DjantaRoots.Models;
using Microsoft.Extensions.Options;

namespace DjantaRoots.Services;

public interface ISiteSettingsStore
{
    SiteSettings Get();
    Task SaveAsync(SiteSettings settings);
}

public class SiteSettingsStore(IWebHostEnvironment env, IOptions<SiteSettings> defaults) : ISiteSettingsStore
{
    private readonly string _filePath = Path.Combine(env.ContentRootPath, "App_Data", "site-settings.json");
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public SiteSettings Get()
    {
        if (!File.Exists(_filePath))
        {
            return Clone(defaults.Value);
        }

        try
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<SiteSettings>(json) ?? Clone(defaults.Value);
        }
        catch
        {
            return Clone(defaults.Value);
        }
    }

    public async Task SaveAsync(SiteSettings settings)
    {
        var dir = Path.GetDirectoryName(_filePath)!;
        Directory.CreateDirectory(dir);
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }

    private static SiteSettings Clone(SiteSettings source) => new()
    {
        Phone = source.Phone,
        Email = source.Email,
        WhatsApp = source.WhatsApp,
        FacebookUrl = source.FacebookUrl,
        InstagramUrl = source.InstagramUrl,
        TikTokUrl = source.TikTokUrl
    };
}

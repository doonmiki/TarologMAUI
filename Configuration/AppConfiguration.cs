using System.Text.Json;

namespace TarologMAUI.Configuration;

public static class AppConfiguration
{
    public static async Task<AstrologyApiOptions> LoadAstrologyApiOptionsAsync()
    {
        var options = new AstrologyApiOptions();

        try
        {
            await using var stream = await FileSystem.OpenAppPackageFileAsync("appsettings.json");
            var document = await JsonDocument.ParseAsync(stream);
            if (document.RootElement.TryGetProperty(AstrologyApiOptions.SectionName, out var section))
            {
                if (section.TryGetProperty(nameof(AstrologyApiOptions.BaseUrl), out var baseUrl))
                    options.BaseUrl = baseUrl.GetString() ?? options.BaseUrl;

                if (section.TryGetProperty(nameof(AstrologyApiOptions.ApiKey), out var apiKey))
                    options.ApiKey = apiKey.GetString() ?? string.Empty;
            }
        }
        catch
        {
            // appsettings.json is optional at runtime.
        }

        var storedKey = Preferences.Default.Get(AstrologyApiOptions.PreferencesApiKey, string.Empty);
        if (!string.IsNullOrWhiteSpace(storedKey))
            options.ApiKey = storedKey;

        return options;
    }

    public static void SaveApiKey(string apiKey) =>
        Preferences.Default.Set(AstrologyApiOptions.PreferencesApiKey, apiKey.Trim());
}

namespace TarologMAUI.Configuration;

public sealed class AstrologyApiOptions
{
    public const string SectionName = "AstrologyApi";
    public const string PreferencesApiKey = "astrology_api_key";

    public string BaseUrl { get; set; } = "https://api.astrology-api.io";
    public string ApiKey { get; set; } = string.Empty;
}

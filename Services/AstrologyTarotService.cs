using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TarologMAUI.Configuration;
using TarologMAUI.Models;

namespace TarologMAUI.Services;

public sealed class AstrologyTarotService : IAstrologyTarotService
{
    private const string ThreeCardEndpoint = "/api/v3/tarot/reports/three-card";
    private readonly HttpClient _httpClient;
    private string _apiKey = string.Empty;

    public AstrologyTarotService(HttpClient httpClient, AstrologyApiOptions options)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
        _httpClient.Timeout = TimeSpan.FromSeconds(45);
        UpdateApiKey(options.ApiKey);
    }

    public bool HasApiKey => !string.IsNullOrWhiteSpace(_apiKey);

    public void UpdateApiKey(string apiKey)
    {
        _apiKey = apiKey.Trim();
        _httpClient.DefaultRequestHeaders.Authorization = null;
        if (HasApiKey)
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public async Task<string> GetThreeCardReadingAsync(string question, CancellationToken cancellationToken = default)
    {
        if (!HasApiKey)
            throw new InvalidOperationException("Укажите API-ключ Astrology API в настройках приложения.");

        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Введите вопрос для расклада.", nameof(question));

        var request = new TarotReportRequest
        {
            SpreadType = "three_card",
            LifeArea = LifeAreaMapper.MapFromQuestion(question),
            InterpretationDepth = "detailed",
            Language = "ru",
            IncludeDignities = true
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, ThreeCardEndpoint)
        {
            Content = JsonContent.Create(request)
        };
        httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(BuildApiErrorMessage(response.StatusCode, body));

        return TarotResponseFormatter.Format(question, body);
    }

    private static string BuildApiErrorMessage(System.Net.HttpStatusCode statusCode, string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            if (document.RootElement.TryGetProperty("message", out var message))
                return $"Ошибка API ({(int)statusCode}): {message.GetString()}";

            if (document.RootElement.TryGetProperty("error", out var error))
                return $"Ошибка API ({(int)statusCode}): {error.GetString()}";
        }
        catch
        {
            // Ignore JSON parse errors.
        }

        return $"Ошибка API ({(int)statusCode}). Проверьте ключ и лимит запросов.";
    }
}

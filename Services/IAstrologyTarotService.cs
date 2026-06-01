namespace TarologMAUI.Services;

public interface IAstrologyTarotService
{
    Task<string> GetThreeCardReadingAsync(string question, CancellationToken cancellationToken = default);
    void UpdateApiKey(string apiKey);
    bool HasApiKey { get; }
}

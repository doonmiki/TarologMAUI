using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TarologMAUI.Configuration;
using TarologMAUI.Models;
using TarologMAUI.Services;

namespace TarologMAUI.ViewModels;

public partial class ChatViewModel : ObservableObject
{
    public const string Disclaimer =
        "Это приложение создано в развлекательных целях и не несет ответственности за достоверность предоставленной информации.";

    private readonly IAstrologyTarotService _tarotService;

    public ObservableCollection<ChatMessage> Messages { get; } = new();

    [ObservableProperty]
    private string _questionText = string.Empty;

    [ObservableProperty]
    private string _apiKey = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _showSettings;

    public ChatViewModel(IAstrologyTarotService tarotService)
    {
        _tarotService = tarotService;
        Messages.Add(new ChatMessage
        {
            IsUser = false,
            Content = "Добро пожаловать! Задайте вопрос — я сделаю тарологический расклад из трёх карт с AI-интерпретацией через Astrology API."
        });
    }

    public void InitializeApiKey(string apiKey) => ApiKey = apiKey;

    [RelayCommand]
    private void ToggleSettings() => ShowSettings = !ShowSettings;

    [RelayCommand]
    private void SaveApiKey()
    {
        if (string.IsNullOrWhiteSpace(ApiKey))
        {
            ErrorMessage = "Введите API-ключ.";
            return;
        }

        AppConfiguration.SaveApiKey(ApiKey);
        _tarotService.UpdateApiKey(ApiKey);
        ErrorMessage = null;
        ShowSettings = false;

        Messages.Add(new ChatMessage
        {
            IsUser = false,
            Content = "API-ключ сохранён. Можно задавать вопросы."
        });
    }

    [RelayCommand(CanExecute = nameof(CanSend))]
    private async Task SendAsync()
    {
        var question = QuestionText.Trim();
        if (string.IsNullOrWhiteSpace(question))
            return;

        ErrorMessage = null;
        IsBusy = true;
        QuestionText = string.Empty;

        Messages.Add(new ChatMessage { IsUser = true, Content = question });

        try
        {
            var answer = await _tarotService.GetThreeCardReadingAsync(question);
            Messages.Add(new ChatMessage { IsUser = false, Content = answer });
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Messages.Add(new ChatMessage
            {
                IsUser = false,
                Content = $"Не удалось получить ответ: {ex.Message}"
            });
        }
        finally
        {
            IsBusy = false;
            SendCommand.NotifyCanExecuteChanged();
        }
    }

    private bool CanSend() => !IsBusy && !string.IsNullOrWhiteSpace(QuestionText);

    partial void OnQuestionTextChanged(string value) => SendCommand.NotifyCanExecuteChanged();

    partial void OnIsBusyChanged(bool value) => SendCommand.NotifyCanExecuteChanged();
}

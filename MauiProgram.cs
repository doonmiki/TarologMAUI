using Microsoft.Extensions.Logging;
using TarologMAUI.Configuration;
using TarologMAUI.Services;
using TarologMAUI.ViewModels;
using TarologMAUI.Views;

namespace TarologMAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        var apiOptions = AppConfiguration.LoadAstrologyApiOptionsAsync()
            .GetAwaiter()
            .GetResult();

        builder.Services.AddSingleton(apiOptions);
        builder.Services.AddHttpClient<IAstrologyTarotService, AstrologyTarotService>();
        builder.Services.AddSingleton<ChatViewModel>();
        builder.Services.AddSingleton<ChatPage>();

        builder.Services.AddSingleton<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}

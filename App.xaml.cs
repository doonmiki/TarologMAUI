using Microsoft.Extensions.DependencyInjection;

namespace TarologMAUI;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var services = IPlatformApplication.Current?.Services
            ?? throw new InvalidOperationException("Службы приложения не инициализированы.");

        return new Window(services.GetRequiredService<AppShell>());
    }
}

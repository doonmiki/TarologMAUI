using TarologMAUI.Views;

namespace TarologMAUI;

public partial class AppShell : Shell
{
    public AppShell(ChatPage chatPage)
    {
        InitializeComponent();

        Items.Add(new ShellContent
        {
            Title = "Чат",
            Content = chatPage,
            Route = "ChatPage"
        });
    }
}

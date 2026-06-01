using TarologMAUI.Configuration;
using TarologMAUI.ViewModels;

namespace TarologMAUI.Views;

public partial class ChatPage : ContentPage
{
    public ChatPage(ChatViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ChatViewModel vm)
        {
            var options = await AppConfiguration.LoadAstrologyApiOptionsAsync();
            vm.InitializeApiKey(options.ApiKey);
        }
    }
}

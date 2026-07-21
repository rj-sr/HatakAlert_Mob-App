using HatakAlert_Mob_App.ViewModels;

namespace HatakAlert_Mob_App.Views;

public partial class ChatPage : ContentPage
{
    public ChatPage(ChatViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

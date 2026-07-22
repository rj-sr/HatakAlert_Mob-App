using HatakAlert_Mob_App.ViewModels;

namespace HatakAlert_Mob_App.Views;

public partial class AuthPage : ContentPage
{
    public AuthPage(AuthViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
}

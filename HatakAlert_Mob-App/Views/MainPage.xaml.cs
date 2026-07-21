using HatakAlert_Mob_App.ViewModels;

namespace HatakAlert_Mob_App.Views;

public partial class MainPage : ContentPage
{
    public MainPage(VerificationViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

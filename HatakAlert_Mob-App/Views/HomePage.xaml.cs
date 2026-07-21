using HatakAlert_Mob_App.ViewModels;

namespace HatakAlert_Mob_App.Views;

public partial class HomePage : ContentPage
{
    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

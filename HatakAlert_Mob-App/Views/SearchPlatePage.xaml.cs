using HatakAlert_Mob_App.ViewModels;

namespace HatakAlert_Mob_App.Views;

public partial class SearchPlatePage : ContentPage
{
    public SearchPlatePage(SearchPlateViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

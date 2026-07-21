using HatakAlert_Mob_App.ViewModels;

namespace HatakAlert_Mob_App.Views;

public partial class MapPage : ContentPage
{
    public MapPage(MapViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

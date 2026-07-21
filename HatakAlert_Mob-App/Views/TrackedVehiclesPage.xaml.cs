using HatakAlert_Mob_App.ViewModels;

namespace HatakAlert_Mob_App.Views;

public partial class TrackedVehiclesPage : ContentPage
{
    public TrackedVehiclesPage(TrackedVehiclesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

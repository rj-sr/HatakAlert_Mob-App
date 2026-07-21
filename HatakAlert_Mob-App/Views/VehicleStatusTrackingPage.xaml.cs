using HatakAlert_Mob_App.ViewModels;

namespace HatakAlert_Mob_App.Views;

public partial class VehicleStatusTrackingPage : ContentPage
{
    public VehicleStatusTrackingPage(VehicleStatusTrackingViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

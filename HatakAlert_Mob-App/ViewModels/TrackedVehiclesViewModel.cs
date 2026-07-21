using System.Collections.ObjectModel;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class TrackedVehiclesViewModel
{
    private readonly IHomeService _homeService;
    private readonly INavigationService _navigation;

    public TrackedVehiclesViewModel(IHomeService homeService, INavigationService navigation)
    {
        _homeService = homeService;
        _navigation = navigation;
        OpenVehicleCommand = new Command<TrackedVehicle>(async vehicle =>
        {
            if (vehicle is not null)
                await _navigation.GoToVehicleStatusAsync(vehicle.TowRecordId);
        });
        BackCommand = new Command(async () => await _navigation.GoBackAsync());
    }

    public ObservableCollection<TrackedVehicle> Vehicles { get; } = [];
    public ICommand OpenVehicleCommand { get; }
    public ICommand BackCommand { get; }

    public async Task InitializeAsync()
    {
        var vehicles = await _homeService.GetTrackedVehiclesAsync();
        Vehicles.Clear();
        foreach (var vehicle in vehicles)
            Vehicles.Add(vehicle);
    }
}

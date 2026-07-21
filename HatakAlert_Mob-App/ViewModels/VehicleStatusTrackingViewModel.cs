using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class VehicleStatusTrackingViewModel : INotifyPropertyChanged
{
    private readonly ITowRecordService _towRecords;
    private readonly INavigationService _navigation;
    private VehicleStatusTracking? _tracking;

    public VehicleStatusTrackingViewModel(ITowRecordService towRecords, INavigationService navigation)
    {
        _towRecords = towRecords;
        _navigation = navigation;
        BackCommand = new Command(async () => await _navigation.GoBackAsync());
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<VehicleStatusStep> Steps { get; } = [];
    public string ReferenceNumber => _tracking?.ReferenceNumber ?? string.Empty;
    public string PlateNumber => _tracking?.PlateNumber ?? string.Empty;
    public string VehicleDescription => _tracking?.VehicleDescription ?? string.Empty;
    public string Status => _tracking?.Status ?? string.Empty;
    public string TowedOn => _tracking?.TowedOn ?? string.Empty;
    public ICommand BackCommand { get; }

    public async Task InitializeAsync(string towRecordId)
    {
        _tracking = await _towRecords.GetVehicleStatusAsync(towRecordId);
        Steps.Clear();
        foreach (var step in _tracking.Steps)
            Steps.Add(step);

        foreach (var name in new[] { nameof(ReferenceNumber), nameof(PlateNumber), nameof(VehicleDescription), nameof(Status), nameof(TowedOn) })
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

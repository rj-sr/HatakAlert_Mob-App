using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class ReadyForReleaseViewModel : INotifyPropertyChanged
{
    private readonly ITowRecordService _service;
    private readonly INavigationService _navigation;
    private ReleaseDetails? _details;

    public ReadyForReleaseViewModel(ITowRecordService service, INavigationService navigation)
    {
        _service = service;
        _navigation = navigation;
        BackCommand = new Command(async () => await _navigation.GoBackAsync());
        ViewMapCommand = new Command(async () => await ViewMapAsync());
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<ReleaseRequirement> Requirements { get; } = [];
    public string ReferenceNumber => _details?.ReferenceNumber ?? string.Empty;
    public string FacilityName => _details?.FacilityName ?? string.Empty;
    public string FacilityAddress => _details?.FacilityAddress ?? string.Empty;
    public string OperatingDays => _details?.OperatingDays ?? string.Empty;
    public string OperatingHours => _details?.OperatingHours ?? string.Empty;
    public ICommand BackCommand { get; }
    public ICommand ViewMapCommand { get; }

    public async Task InitializeAsync(string towRecordId)
    {
        _details = await _service.GetReleaseDetailsAsync(towRecordId);
        Requirements.Clear();
        foreach (var requirement in _details.Requirements) Requirements.Add(requirement);
        foreach (var name in new[] { nameof(ReferenceNumber), nameof(FacilityName), nameof(FacilityAddress), nameof(OperatingDays), nameof(OperatingHours) })
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    private Task ViewMapAsync() => _details is null
        ? Task.CompletedTask
        : _navigation.GoToMapAsync(_details.MapLocation);
}

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;
using HatakAlert_Mob_App.Helpers;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class MapViewModel(INavigationService navigationService) : INotifyPropertyChanged
{
    private TowMapLocation? _location;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string MapUrl => _location is null
        ? "about:blank"
        : $"https://www.google.com/maps/embed/v1/place?key={Uri.EscapeDataString(Variables.GoogleMapsApiKey)}&q={_location.Latitude},{_location.Longitude}&zoom=15";
    public string Name => _location?.Name ?? string.Empty;
    public string Hours => _location?.Hours ?? string.Empty;
    public string Address => _location?.Address ?? string.Empty;
    public string PhoneNumber => _location?.PhoneNumber ?? string.Empty;
    public ICommand BackCommand { get; } = new Command(async () => await navigationService.GoBackAsync());

    public void Initialize(TowMapLocation location)
    {
        _location = location;
        OnPropertyChanged(nameof(MapUrl));
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(Hours));
        OnPropertyChanged(nameof(Address));
        OnPropertyChanged(nameof(PhoneNumber));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

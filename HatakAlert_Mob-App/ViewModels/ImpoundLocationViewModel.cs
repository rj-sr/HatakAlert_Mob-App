using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;
using HatakAlert_Mob_App.Helpers;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class ImpoundLocationViewModel : INotifyPropertyChanged
{
    private readonly ITowRecordService _service;
    private readonly INavigationService _navigation;
    private TowRecordDetails? _details;
    private TowRoute? _route;

    public ImpoundLocationViewModel(ITowRecordService service, INavigationService navigation)
    {
        _service = service;
        _navigation = navigation;
        BackCommand = new Command(async () => await _navigation.GoBackAsync());
        ViewMapCommand = new Command(async () => await ViewMapAsync());
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public string ReferenceNumber => _details?.ReferenceNumber ?? string.Empty;
    public string PlateNumber => _details?.PlateNumber ?? string.Empty;
    public string VehicleDescription => _details?.VehicleDescription ?? string.Empty;
    public string PaymentStatus => _details?.PaymentStatus ?? string.Empty;
    public string TowedOn => _details?.TowedOn ?? string.Empty;
    public string FacilityName => _route?.Destination.Name ?? string.Empty;
    public string FacilityAddress => _route?.Destination.Address ?? string.Empty;
    public string OriginName => _route?.OriginName ?? string.Empty;
    public string OriginAddress => _route?.OriginAddress ?? string.Empty;
    public string EstimatedTime => _route?.EstimatedTime ?? string.Empty;
    public string Distance => _route?.Distance ?? string.Empty;
    public string DestinationName => _route?.Destination.Name ?? string.Empty;
    public string DestinationAddress => _route?.Destination.Address ?? string.Empty;
    public string RouteMapUrl => _route is null
        ? "about:blank"
        : $"https://www.google.com/maps/embed/v1/directions?key={Uri.EscapeDataString(Variables.GoogleMapsApiKey)}&origin={_route.OriginLatitude},{_route.OriginLongitude}&destination={_route.Destination.Latitude},{_route.Destination.Longitude}&mode=driving";
    public ICommand BackCommand { get; }
    public ICommand ViewMapCommand { get; }

    public async Task InitializeAsync(string towRecordId)
    {
        _details = await _service.GetTowRecordDetailsAsync(towRecordId);
        _route = await _service.GetTowRouteAsync(towRecordId);
        foreach (var name in new[] { nameof(ReferenceNumber), nameof(PlateNumber), nameof(VehicleDescription), nameof(PaymentStatus), nameof(TowedOn), nameof(FacilityName), nameof(FacilityAddress), nameof(OriginName), nameof(OriginAddress), nameof(EstimatedTime), nameof(Distance), nameof(DestinationName), nameof(DestinationAddress), nameof(RouteMapUrl) })
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    private Task ViewMapAsync() => _route is null ? Task.CompletedTask : _navigation.GoToMapAsync(_route.Destination);
}

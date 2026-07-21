using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class HomeViewModel : INotifyPropertyChanged
{
    private readonly IHomeService _homeService;
    private readonly INavigationService _navigationService;
    private string _userName = string.Empty;
    private string _searchText = string.Empty;
    private RecentActivity? _recentActivity;

    public HomeViewModel(IHomeService homeService, INavigationService navigationService)
    {
        _homeService = homeService;
        _navigationService = navigationService;
        AskAiCommand = new Command(async () => await _navigationService.GoToChatAsync());
        SearchPlateCommand = new Command(async () => await _navigationService.GoToSearchPlateAsync());
        MyVehiclesCommand = new Command(async () => await _homeService.OpenMyVehiclesAsync());
        TrackStatusCommand = new Command(async () => await _navigationService.GoToTrackedVehiclesAsync());
        NotificationsCommand = new Command(async () => await _navigationService.GoToNotificationsAsync());
        ViewDetailsCommand = new Command(async () => await _homeService.OpenActivityDetailsAsync());

        _ = LoadDashboardAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string UserName
    {
        get => _userName;
        private set => SetProperty(ref _userName, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public string PlateNumber => _recentActivity?.PlateNumber ?? string.Empty;
    public string VehicleDescription => _recentActivity?.VehicleDescription ?? string.Empty;
    public string ActivityStatus => _recentActivity?.Status ?? string.Empty;
    public string ActivityLocation => _recentActivity?.Location ?? string.Empty;
    public string ActivityDate => _recentActivity?.ActivityDate ?? string.Empty;

    public ICommand AskAiCommand { get; }
    public ICommand SearchPlateCommand { get; }
    public ICommand MyVehiclesCommand { get; }
    public ICommand TrackStatusCommand { get; }
    public ICommand NotificationsCommand { get; }
    public ICommand ViewDetailsCommand { get; }

    private async Task LoadDashboardAsync()
    {
        var dashboard = await _homeService.GetDashboardAsync();
        UserName = dashboard.UserName;
        _recentActivity = dashboard.RecentActivity;
        OnPropertyChanged(nameof(PlateNumber));
        OnPropertyChanged(nameof(VehicleDescription));
        OnPropertyChanged(nameof(ActivityStatus));
        OnPropertyChanged(nameof(ActivityLocation));
        OnPropertyChanged(nameof(ActivityDate));
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        OnPropertyChanged(propertyName);
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

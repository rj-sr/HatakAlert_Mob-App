using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class SearchPlateViewModel : INotifyPropertyChanged
{
    private readonly IPlateSearchService _plateSearchService;
    private readonly INavigationService _navigationService;
    private string _plateNumber = string.Empty;
    private bool _isLoading;
    private PlateSearchResult? _searchResult;

    public SearchPlateViewModel(
        IPlateSearchService plateSearchService,
        INavigationService navigationService)
    {
        _plateSearchService = plateSearchService;
        _navigationService = navigationService;
        SearchCommand = new Command(async () => await SearchAsync(), () => CanSearch);
        ViewTowRecordCommand = new Command(async () => await ViewTowRecordAsync(), () => IsSuccess);
        BackCommand = new Command(async () => await _navigationService.GoBackAsync());
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string UserName => "Juan Dela Cruz";

    public string PlateNumber
    {
        get => _plateNumber;
        set
        {
            if (!SetProperty(ref _plateNumber, value))
                return;

            OnPropertyChanged(nameof(CanSearch));
            ((Command)SearchCommand).ChangeCanExecute();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (!SetProperty(ref _isLoading, value))
                return;

            OnPropertyChanged(nameof(IsNotLoading));
            OnPropertyChanged(nameof(CanSearch));
            ((Command)SearchCommand).ChangeCanExecute();
        }
    }

    public bool IsNotLoading => !IsLoading;
    public bool CanSearch => !IsLoading && !string.IsNullOrWhiteSpace(PlateNumber);
    public PlateSearchResult? SearchResult => _searchResult;
    public bool IsSuccess => SearchResult?.Status == PlateSearchStatus.Success;
    public bool IsInvalid => SearchResult?.Status == PlateSearchStatus.Invalid;
    public bool IsNoRecord => SearchResult?.Status == PlateSearchStatus.NoRecord;
    public string VehicleDescription => SearchResult?.VehicleDescription ?? string.Empty;
    public string TowDate => SearchResult?.TowDate ?? string.Empty;
    public string PaymentStatus => SearchResult?.PaymentStatus ?? string.Empty;
    public string NoRecordMessage => SearchResult is null
        ? string.Empty
        : $"No towing record was found for {SearchResult.PlateNumber}. The absence of a towing record does not confirm the vehicle has not been stolen. If your vehicle is missing, please contact the PNP.";

    public ICommand SearchCommand { get; }
    public ICommand ViewTowRecordCommand { get; }
    public ICommand BackCommand { get; }

    private async Task SearchAsync()
    {
        if (!CanSearch)
            return;

        try
        {
            // Clear the previous outcome so every press visibly starts a fresh fetch.
            _searchResult = null;
            NotifySearchResult();
            IsLoading = true;
            _searchResult = await _plateSearchService.SearchAsync(PlateNumber);
            NotifySearchResult();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ViewTowRecordAsync()
    {
        if (SearchResult?.TowRecordId is { } towRecordId)
            await _navigationService.GoToTowSummaryAsync(towRecordId);
    }

    private void NotifySearchResult()
    {
        OnPropertyChanged(nameof(SearchResult));
        OnPropertyChanged(nameof(IsSuccess));
        OnPropertyChanged(nameof(IsInvalid));
        OnPropertyChanged(nameof(IsNoRecord));
        OnPropertyChanged(nameof(VehicleDescription));
        OnPropertyChanged(nameof(TowDate));
        OnPropertyChanged(nameof(PaymentStatus));
        OnPropertyChanged(nameof(NoRecordMessage));
        ((Command)ViewTowRecordCommand).ChangeCanExecute();
    }

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

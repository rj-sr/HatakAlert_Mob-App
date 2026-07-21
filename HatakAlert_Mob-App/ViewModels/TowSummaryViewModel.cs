using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class TowSummaryViewModel : INotifyPropertyChanged
{
    private readonly ITowRecordService _towRecordService;
    private readonly INavigationService _navigationService;
    private TowRecord? _record;
    private bool _isLoading;

    public TowSummaryViewModel(
        ITowRecordService towRecordService,
        INavigationService navigationService)
    {
        _towRecordService = towRecordService;
        _navigationService = navigationService;
        BackCommand = new Command(async () => await _navigationService.GoBackAsync());
        ViewMapCommand = new Command(async () => await ViewMapAsync());
        PayNowCommand = new Command(async () => await OpenPaymentAsync());
        ViewFullDetailsCommand = new Command(async () => await ViewFullDetailsAsync());
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<RecoveryChecklistItem> RecoveryChecklist { get; } = [];

    public string PlateNumber => _record?.PlateNumber ?? string.Empty;
    public string VehicleDescription => _record?.VehicleDescription ?? string.Empty;
    public string PaymentStatus => _record?.PaymentStatus ?? string.Empty;
    public string AmountDue => _record is null ? string.Empty : $"₱ {_record.AmountDue:N0}";
    public string Violation => _record?.Violation ?? string.Empty;
    public string TowedOn => _record?.TowedOn ?? string.Empty;
    public string TowLocation => _record?.TowLocation ?? string.Empty;
    public string ImpoundFacility => _record?.ImpoundFacility ?? string.Empty;
    public string ReferenceNumber => _record?.ReferenceNumber ?? string.Empty;

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (_isLoading == value)
                return;
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public ICommand BackCommand { get; }
    public ICommand ViewMapCommand { get; }
    public ICommand PayNowCommand { get; }
    public ICommand ViewFullDetailsCommand { get; }

    public async Task InitializeAsync(string towRecordId)
    {
        try
        {
            IsLoading = true;
            _record = await _towRecordService.GetTowRecordAsync(towRecordId);
            RecoveryChecklist.Clear();
            foreach (var item in _record.RecoveryChecklist)
                RecoveryChecklist.Add(item);
            NotifyRecord();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ViewMapAsync()
    {
        if (_record is null)
            return;
        var location = await _towRecordService.GetMapLocationAsync(_record.Id);
        await _navigationService.GoToMapAsync(location);
    }

    private Task OpenPaymentAsync() => _record is null
        ? Task.CompletedTask
        : _navigationService.GoToPaymentAsync(_record.Id);

    private Task ViewFullDetailsAsync() => _record is null
        ? Task.CompletedTask
        : _navigationService.GoToTowRecordDetailsAsync(_record.Id);

    private void NotifyRecord()
    {
        OnPropertyChanged(nameof(PlateNumber));
        OnPropertyChanged(nameof(VehicleDescription));
        OnPropertyChanged(nameof(PaymentStatus));
        OnPropertyChanged(nameof(AmountDue));
        OnPropertyChanged(nameof(Violation));
        OnPropertyChanged(nameof(TowedOn));
        OnPropertyChanged(nameof(TowLocation));
        OnPropertyChanged(nameof(ImpoundFacility));
        OnPropertyChanged(nameof(ReferenceNumber));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

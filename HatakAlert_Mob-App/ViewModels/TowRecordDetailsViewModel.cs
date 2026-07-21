using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class TowRecordDetailsViewModel : INotifyPropertyChanged
{
    private readonly ITowRecordService _service;
    private readonly INavigationService _navigation;
    private TowRecordDetails? _details;

    public TowRecordDetailsViewModel(ITowRecordService service, INavigationService navigation)
    {
        _service = service;
        _navigation = navigation;
        BackCommand = new Command(async () => await _navigation.GoBackAsync());
        ViewEvidenceCommand = new Command(async () => await ViewEvidenceAsync());
        ViewLocationCommand = new Command(async () => await ViewLocationAsync());
        PayNowCommand = new Command(async () => await PayNowAsync());
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<TowProgressStep> Progress { get; } = [];
    public string ReferenceNumber => _details?.ReferenceNumber ?? string.Empty;
    public string PlateNumber => _details?.PlateNumber ?? string.Empty;
    public string VehicleDescription => _details?.VehicleDescription ?? string.Empty;
    public string PaymentStatus => _details?.PaymentStatus ?? string.Empty;
    public string TowedOn => _details?.TowedOn ?? string.Empty;
    public string Violation => _details?.Violation ?? string.Empty;
    public string ViolationCode => _details?.ViolationCode ?? string.Empty;
    public string TowingOfficer => _details?.TowingOfficer ?? string.Empty;
    public string TowingLocation => _details?.TowingLocation ?? string.Empty;
    public string ImpoundFacility => _details?.ImpoundFacility ?? string.Empty;
    public string TowFee => _details is null ? string.Empty : $"₱ {_details.TowFee:N2}";
    public string Penalty => _details is null ? string.Empty : $"₱ {_details.Penalty:N2}";
    public string TotalAmount => _details is null ? string.Empty : $"₱ {_details.TowFee + _details.Penalty:N2}";
    public ICommand BackCommand { get; }
    public ICommand ViewEvidenceCommand { get; }
    public ICommand ViewLocationCommand { get; }
    public ICommand PayNowCommand { get; }

    public async Task InitializeAsync(string towRecordId)
    {
        _details = await _service.GetTowRecordDetailsAsync(towRecordId);
        Progress.Clear();
        foreach (var step in _details.Progress) Progress.Add(step);
        NotifyAll();
    }

    private Task ViewEvidenceAsync() => _details is null ? Task.CompletedTask : _navigation.GoToPhotoEvidenceAsync(_details.TowRecordId);
    private Task ViewLocationAsync() => _details is null ? Task.CompletedTask : _navigation.GoToImpoundLocationAsync(_details.TowRecordId);
    private Task PayNowAsync() => _details is null ? Task.CompletedTask : _navigation.GoToPaymentAsync(_details.TowRecordId);

    private void NotifyAll()
    {
        foreach (var name in new[] { nameof(ReferenceNumber), nameof(PlateNumber), nameof(VehicleDescription), nameof(PaymentStatus), nameof(TowedOn), nameof(Violation), nameof(ViolationCode), nameof(TowingOfficer), nameof(TowingLocation), nameof(ImpoundFacility), nameof(TowFee), nameof(Penalty), nameof(TotalAmount) })
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

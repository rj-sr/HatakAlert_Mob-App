using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class PhotoEvidenceViewModel : INotifyPropertyChanged
{
    private readonly ITowRecordService _service;
    private readonly INavigationService _navigation;
    private PhotoEvidence? _evidence;
    private int _selectedPhotoIndex;

    public PhotoEvidenceViewModel(ITowRecordService service, INavigationService navigation)
    {
        _service = service;
        _navigation = navigation;
        BackCommand = new Command(async () => await _navigation.GoBackAsync());
        PreviousPhotoCommand = new Command(SelectPreviousPhoto);
        NextPhotoCommand = new Command(SelectNextPhoto);
        SelectPhotoCommand = new Command<EvidencePhotoItem>(SelectPhoto);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<EvidencePhotoItem> Photos { get; } = [];
    public string ReferenceNumber => _evidence?.ReferenceNumber ?? string.Empty;
    public string PlateNumber => _evidence?.PlateNumber ?? string.Empty;
    public string VehicleDescription => _evidence?.VehicleDescription ?? string.Empty;
    public string PaymentStatus => _evidence?.PaymentStatus ?? string.Empty;
    public string TowedOn => _evidence?.TowedOn ?? string.Empty;
    public string CapturedOn => _evidence?.CapturedOn ?? string.Empty;
    public string CapturedBy => _evidence?.CapturedBy ?? string.Empty;
    public string TowingLocation => _evidence?.TowingLocation ?? string.Empty;
    public string Violation => _evidence?.Violation ?? string.Empty;
    public string CurrentPhotoUrl => _evidence?.PhotoUrls.ElementAtOrDefault(_selectedPhotoIndex) ?? string.Empty;
    public ICommand BackCommand { get; }
    public ICommand PreviousPhotoCommand { get; }
    public ICommand NextPhotoCommand { get; }
    public ICommand SelectPhotoCommand { get; }

    public async Task InitializeAsync(string towRecordId)
    {
        _evidence = await _service.GetPhotoEvidenceAsync(towRecordId);
        _selectedPhotoIndex = 0;
        RefreshPhotos();
        foreach (var name in new[] { nameof(ReferenceNumber), nameof(PlateNumber), nameof(VehicleDescription), nameof(PaymentStatus), nameof(TowedOn), nameof(CapturedOn), nameof(CapturedBy), nameof(TowingLocation), nameof(Violation), nameof(CurrentPhotoUrl) })
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    private void SelectPreviousPhoto()
    {
        if (_evidence?.PhotoUrls.Count is not > 0) return;
        _selectedPhotoIndex = (_selectedPhotoIndex - 1 + _evidence.PhotoUrls.Count) % _evidence.PhotoUrls.Count;
        RefreshPhotos();
    }

    private void SelectNextPhoto()
    {
        if (_evidence?.PhotoUrls.Count is not > 0) return;
        _selectedPhotoIndex = (_selectedPhotoIndex + 1) % _evidence.PhotoUrls.Count;
        RefreshPhotos();
    }

    private void SelectPhoto(EvidencePhotoItem? photo)
    {
        if (_evidence is null || photo is null) return;
        var index = _evidence.PhotoUrls.ToList().IndexOf(photo.Url);
        if (index < 0) return;
        _selectedPhotoIndex = index;
        RefreshPhotos();
    }

    private void RefreshPhotos()
    {
        Photos.Clear();
        if (_evidence is not null)
        {
            for (var i = 0; i < _evidence.PhotoUrls.Count; i++)
                Photos.Add(new EvidencePhotoItem(_evidence.PhotoUrls[i], i == _selectedPhotoIndex));
        }
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentPhotoUrl)));
    }
}

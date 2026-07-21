using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class NotificationsViewModel : INotifyPropertyChanged
{
    private readonly INotificationService _notificationService;
    private readonly INavigationService _navigationService;
    private bool _isLoading;

    public NotificationsViewModel(
        INotificationService notificationService,
        INavigationService navigationService)
    {
        _notificationService = notificationService;
        _navigationService = navigationService;
        BackCommand = new Command(async () => await navigationService.GoBackAsync());
        MarkAllReadCommand = new Command(async () => await MarkAllReadAsync());
        NotificationTappedCommand = new Command<NotificationItem>(async item => await OpenNotificationAsync(item));
        _ = LoadAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string UserName => "Juan Dela Cruz";
    public string SearchText { get; set; } = string.Empty;
    public ObservableCollection<NotificationItem> Notifications { get; } = [];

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
    public ICommand MarkAllReadCommand { get; }
    public ICommand NotificationTappedCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            IsLoading = true;
            var notifications = await _notificationService.GetNotificationsAsync();
            foreach (var notification in notifications)
                Notifications.Add(notification);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task MarkAllReadAsync()
    {
        await _notificationService.MarkAllAsReadAsync();
        foreach (var notification in Notifications)
            notification.IsRead = true;
    }

    private async Task OpenNotificationAsync(NotificationItem? item)
    {
        if (item is null)
            return;

        item.IsRead = true;
        if (item.Destination == NotificationDestination.ReadyForRelease && item.TowRecordId is { } towRecordId)
            await _navigationService.GoToReadyForReleaseAsync(towRecordId);
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

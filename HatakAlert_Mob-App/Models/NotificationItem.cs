using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HatakAlert_Mob_App.Models;

public enum NotificationDestination
{
    None,
    ReadyForRelease
}

public sealed class NotificationItem : INotifyPropertyChanged
{
    private bool _isRead;

    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Message { get; init; }
    public required string TimeAgo { get; init; }
    public required string IconText { get; init; }
    public required Color AccentColor { get; init; }
    public string? TowRecordId { get; init; }
    public NotificationDestination Destination { get; init; }

    public bool IsRead
    {
        get => _isRead;
        set
        {
            if (_isRead == value)
                return;

            _isRead = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(BackgroundColor));
        }
    }

    public Color BackgroundColor => IsRead ? Colors.White : Color.FromArgb("#CDDAFF");

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

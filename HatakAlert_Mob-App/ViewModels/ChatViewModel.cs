using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class ChatViewModel : INotifyPropertyChanged
{
    private readonly IChatService _chatService;
    private readonly INavigationService _navigationService;
    private string _conversationId = string.Empty;
    private string _messageText = string.Empty;
    private bool _isBusy;
    private IReadOnlyList<string> _quickReplies = [];

    public ChatViewModel(IChatService chatService, INavigationService navigationService)
    {
        _chatService = chatService;
        _navigationService = navigationService;
        SendCommand = new Command(async () => await SendAsync(MessageText), () => CanSend);
        PromptCommand = new Command<string>(async prompt => await SendAsync(prompt));
        BackCommand = new Command(async () => await _navigationService.GoBackAsync());
        _ = StartConversationAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<ChatMessage> Messages { get; } = [];

    public string MessageText
    {
        get => _messageText;
        set
        {
            if (!SetProperty(ref _messageText, value))
                return;

            OnPropertyChanged(nameof(CanSend));
            ((Command)SendCommand).ChangeCanExecute();
        }
    }

    public bool IsWelcome => Messages.Count == 0;
    public bool IsConversation => !IsWelcome;
    public bool HasQuickReplies => _quickReplies.Count > 0;
    public string QuickReplyOne => _quickReplies.ElementAtOrDefault(0) ?? string.Empty;
    public string QuickReplyTwo => _quickReplies.ElementAtOrDefault(1) ?? string.Empty;
    public string QuickReplyThree => _quickReplies.ElementAtOrDefault(2) ?? string.Empty;
    public bool HasQuickReplyTwo => _quickReplies.Count > 1;
    public bool HasQuickReplyThree => _quickReplies.Count > 2;
    public bool CanSend => !_isBusy && !string.IsNullOrWhiteSpace(MessageText);

    public ICommand SendCommand { get; }
    public ICommand PromptCommand { get; }
    public ICommand BackCommand { get; }

    private async Task StartConversationAsync() =>
        _conversationId = await _chatService.StartConversationAsync();

    private async Task SendAsync(string? message)
    {
        if (_isBusy || string.IsNullOrWhiteSpace(message))
            return;

        _isBusy = true;
        ((Command)SendCommand).ChangeCanExecute();
        Messages.Add(new ChatMessage(message.Trim(), true));
        MessageText = string.Empty;
        NotifyConversationState();

        try
        {
            if (string.IsNullOrEmpty(_conversationId))
                _conversationId = await _chatService.StartConversationAsync();

            var reply = await _chatService.SendMessageAsync(_conversationId, message.Trim());
            Messages.Add(new ChatMessage(reply.Message, false));
            _quickReplies = reply.SuggestedReplies;
            NotifyQuickReplies();
        }
        finally
        {
            _isBusy = false;
            OnPropertyChanged(nameof(CanSend));
            ((Command)SendCommand).ChangeCanExecute();
        }
    }

    private void NotifyConversationState()
    {
        OnPropertyChanged(nameof(IsWelcome));
        OnPropertyChanged(nameof(IsConversation));
    }

    private void NotifyQuickReplies()
    {
        OnPropertyChanged(nameof(HasQuickReplies));
        OnPropertyChanged(nameof(QuickReplyOne));
        OnPropertyChanged(nameof(QuickReplyTwo));
        OnPropertyChanged(nameof(QuickReplyThree));
        OnPropertyChanged(nameof(HasQuickReplyTwo));
        OnPropertyChanged(nameof(HasQuickReplyThree));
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

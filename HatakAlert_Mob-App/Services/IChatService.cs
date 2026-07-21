using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public interface IChatService
{
    Task<string> StartConversationAsync(CancellationToken cancellationToken = default);
    Task<ChatReply> SendMessageAsync(
        string conversationId,
        string message,
        CancellationToken cancellationToken = default);
}

using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public sealed class PlaceholderChatService : IChatService
{
    public Task<string> StartConversationAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with POST /chat/conversations.
        return Task.FromResult("placeholder-conversation-id");
    }

    public Task<ChatReply> SendMessageAsync(
        string conversationId,
        string message,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with POST /chat/conversations/{conversationId}/messages.
        // The real response should provide the assistant message and suggested replies.
        var normalized = message.Replace(" ", string.Empty).ToUpperInvariant();
        var reply = normalized.Contains("ABC123")
            ? new ChatReply(
                "Found it! The vehicle ABC 1234 (Toyota Vios 2022, Silver) was towed on July 21, 2026 at 10:45 AM from Ayala Ave cor. Paseo de Roxas, Makati. It is currently at the MMDA Compound - Buendia. The fee to pay is ₱5,200. Would you like to see the full details?",
                ["Find My Vehicle", "Where is the impound?", "How to pay?"])
            : new ChatReply(
                "I understand your concern. To help you, may I know the plate number of your car?",
                ["ABC 123"]);

        return Task.FromResult(reply);
    }
}

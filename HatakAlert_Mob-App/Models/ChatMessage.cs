namespace HatakAlert_Mob_App.Models;

public sealed record ChatMessage(string Text, bool IsUser)
{
    public bool IsAssistant => !IsUser;
}

public sealed record ChatReply(string Message, IReadOnlyList<string> SuggestedReplies);

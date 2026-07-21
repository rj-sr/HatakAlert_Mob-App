namespace HatakAlert_Mob_App.Services;

public sealed class PlaceholderVerificationService : IVerificationService
{
    public Task<VerificationState> VerifyAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Replace this class with the real verification API implementation.
        // Change the value below to Success, Pending, or Failed to preview each state.
        return Task.FromResult(VerificationState.Success);
    }
}

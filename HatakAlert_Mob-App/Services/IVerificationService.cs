namespace HatakAlert_Mob_App.Services;

public interface IVerificationService
{
    Task<VerificationState> VerifyAsync(CancellationToken cancellationToken = default);
}

public enum VerificationState
{
    Ready,
    Success,
    Pending,
    Failed
}

using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public interface IPaymentService
{
    Task<PaymentDetails> GetPaymentDetailsAsync(
        string towRecordId,
        CancellationToken cancellationToken = default);

    Task<PaymentSession> CreatePaymentSessionAsync(
        string towRecordId,
        string paymentMethodId,
        CancellationToken cancellationToken = default);

    Task<PaymentResult> GetPaymentResultAsync(
        string paymentSessionId,
        CancellationToken cancellationToken = default);
}

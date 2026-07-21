using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public sealed class PlaceholderPaymentService : IPaymentService
{
    // Change to Failed to preview the failed-payment result screen.
    private const PaymentResultStatus PlaceholderResult = PaymentResultStatus.Success;

    public Task<PaymentDetails> GetPaymentDetailsAsync(
        string towRecordId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /towing/records/{towRecordId}/payment-details.
        return Task.FromResult(new PaymentDetails(
            towRecordId,
            "ABC 1234",
            5200m,
            [
                new("Towing Fee", 1200m),
                new("Storage Fee (1 day)", 500m),
                new("Violation Fine", 3500m),
                new("Total", 5200m, true)
            ],
            [
                new("egovpay", "Pay through eGovPay")
            ]));
    }

    public async Task<PaymentSession> CreatePaymentSessionAsync(
        string towRecordId,
        string paymentMethodId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with POST /towing/records/{towRecordId}/payments.
        // The delay keeps the processing screen visible while developing the real handoff.
        await Task.Delay(2500, cancellationToken);
        return new PaymentSession(
            "placeholder-payment-session",
            "https://example.invalid/egovpay-checkout");
    }

    public async Task<PaymentResult> GetPaymentResultAsync(
        string paymentSessionId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /payments/{paymentSessionId}/result or an eGovPay callback.
        await Task.Delay(700, cancellationToken);
        return new PaymentResult(
            PlaceholderResult,
            "placeholder-tow-record-id",
            5200m,
            "EGPAY-HTLK-2026-471829",
            "ABC 1234",
            "via eGovPay · July 21, 2026");
    }
}

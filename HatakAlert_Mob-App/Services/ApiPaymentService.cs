using System.Collections.Concurrent;
using System.Text.Json;
using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public sealed class ApiPaymentService(HatakApiClient api) : IPaymentService
{
    private readonly ConcurrentDictionary<string, PaymentContext> _sessions = new();
    private readonly ConcurrentDictionary<string, PaymentDetails> _details = new();

    public async Task<PaymentDetails> GetPaymentDetailsAsync(
        string towRecordId,
        CancellationToken cancellationToken = default)
    {
        var details = await api.GetAsync<PaymentDetails>(
            $"api/mobile/tows/{Encode(towRecordId)}/payment-details",
            cancellationToken);
        _details[towRecordId] = details;
        return details;
    }

    public async Task<PaymentSession> CreatePaymentSessionAsync(
        string towRecordId,
        string paymentMethodId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await api.PostAsync<PaymentSessionApiResponse>(
                $"api/mobile/tows/{Encode(towRecordId)}/payments",
                new { mobile = (string?)null, email = (string?)null, name = (string?)null },
                cancellationToken);
            var sessionId = response.PaymentUuid.ToString("D");
            _sessions[sessionId] = new PaymentContext(
                response.TowRecordId,
                response.PaymentUuid,
                response.ReferenceNumber,
                null);
            return new PaymentSession(sessionId, response.CheckoutUrl);
        }
        catch (Exception exception) when (exception is HatakApiException or HttpRequestException)
        {
            var sessionId = $"failed-{Guid.NewGuid():N}";
            _sessions[sessionId] = new PaymentContext(towRecordId, Guid.Empty, null, exception.Message);
            return new PaymentSession(sessionId, string.Empty);
        }
    }

    public async Task<PaymentResult> GetPaymentResultAsync(
        string paymentSessionId,
        CancellationToken cancellationToken = default)
    {
        if (!_sessions.TryGetValue(paymentSessionId, out var context))
            return FailedResult(string.Empty, "Payment session not found");
        if (context.Error is not null)
            return FailedResult(context.TowRecordId, context.ReferenceNumber ?? string.Empty);

        var deadline = DateTime.UtcNow.AddMinutes(2);
        while (DateTime.UtcNow < deadline)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var response = await api.GetJsonAsync(
                    $"api/mobile/tows/{Encode(context.TowRecordId)}/payments/{context.PaymentUuid:D}",
                    cancellationToken);
                var status = FindString(response, "status", "payment_status", "state")?.ToLowerInvariant();
                var reference = FindString(response, "refno", "reference_number", "reference")
                    ?? context.ReferenceNumber
                    ?? context.PaymentUuid.ToString("D");

                if (IsSuccess(status))
                    return CreateResult(PaymentResultStatus.Success, context.TowRecordId, reference);
                if (IsFailure(status))
                    return CreateResult(PaymentResultStatus.Failed, context.TowRecordId, reference);
            }
            catch (HatakApiException exception) when ((int)exception.StatusCode >= 500)
            {
                // A transient gateway failure is retried until the polling deadline.
            }
            catch (HttpRequestException)
            {
                // A transient network failure is retried until the polling deadline.
            }

            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
        }

        return FailedResult(context.TowRecordId, context.ReferenceNumber ?? context.PaymentUuid.ToString("D"));
    }

    private PaymentResult CreateResult(PaymentResultStatus status, string towRecordId, string reference)
    {
        _details.TryGetValue(towRecordId, out var details);
        return new PaymentResult(
            status,
            towRecordId,
            details?.TotalAmount ?? 0,
            reference,
            details?.PlateNumber ?? string.Empty,
            $"via eGovPay · {DateTime.Now:MMMM d, yyyy}");
    }

    private PaymentResult FailedResult(string towRecordId, string reference) =>
        CreateResult(PaymentResultStatus.Failed, towRecordId, reference);

    private static bool IsSuccess(string? status) => status is not null &&
        (status.Contains("paid") || status.Contains("success") ||
         status.Contains("complete") || status.Contains("settled"));

    private static bool IsFailure(string? status) => status is not null &&
        (status.Contains("fail") || status.Contains("cancel") ||
         status.Contains("void") || status.Contains("expired") || status.Contains("declined"));

    private static string? FindString(JsonElement element, params string[] names)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (names.Any(name => property.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    if (property.Value.ValueKind == JsonValueKind.String)
                        return property.Value.GetString();
                    if (property.Value.ValueKind is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False)
                        return property.Value.ToString();
                }
            }

            foreach (var property in element.EnumerateObject())
            {
                var nested = FindString(property.Value, names);
                if (!string.IsNullOrWhiteSpace(nested)) return nested;
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                var nested = FindString(item, names);
                if (!string.IsNullOrWhiteSpace(nested)) return nested;
            }
        }

        return null;
    }

    private static string Encode(string value) => Uri.EscapeDataString(value);

    private sealed record PaymentContext(
        string TowRecordId,
        Guid PaymentUuid,
        string? ReferenceNumber,
        string? Error);
}

namespace HatakAlert_Mob_App.Models;

public sealed record PaymentDetails(
    string TowRecordId,
    string PlateNumber,
    decimal TotalAmount,
    IReadOnlyList<PaymentFee> Fees,
    IReadOnlyList<PaymentMethod> PaymentMethods);

public sealed record PaymentFee(string Label, decimal Amount, bool IsTotal = false)
{
    public string AmountText => $"₱{Amount:N0}";
    public Color AmountColor => IsTotal ? Color.FromArgb("#FF151B") : Colors.Black;
}

public sealed record PaymentMethod(string Id, string Name);

public sealed record PaymentSession(string SessionId, string CheckoutUrl);

public enum PaymentResultStatus
{
    Success,
    Failed
}

public sealed record PaymentResult(
    PaymentResultStatus Status,
    string TowRecordId,
    decimal Amount,
    string ReferenceNumber,
    string PlateNumber,
    string ProcessedOn);

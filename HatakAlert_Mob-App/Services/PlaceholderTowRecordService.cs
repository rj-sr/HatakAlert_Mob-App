using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public sealed class PlaceholderTowRecordService : ITowRecordService
{
    private static readonly TowMapLocation Location = new(
        14.4891,
        121.0453,
        "MMDA Compound - Bicutan",
        "Mon–Sat 8:00 AM – 5:00 PM",
        "Doña Soledad Ave, Bicutan, Taguig City",
        "(02) 8882-4591");

    public Task<TowRecord> GetTowRecordAsync(
        string towRecordId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /towing/records/{towRecordId}.
        var record = new TowRecord(
            towRecordId,
            "ABC 123",
            "Toyota Vios 2022 - Silver",
            "Awaiting Payment",
            5200m,
            "No Parking Zone Violation",
            "July 21, 2026, 10:45 AM",
            "Ayala Ave cor. Paseo de Roxas, Makati City",
            "MMDA Compound — Bicutan",
            "HTLK-2026-471829",
            [
                new("Was my vehicle towed?", "Yes — record confirmed", true),
                new("Why was it towed?", "No Parking Zone Violation", true),
                new("Where is it now?", "MMDA Compound — Bicutan", true),
                new("Is there evidence?", "4 photos on record", true),
                new("How do I recover it?", "Pay ₱5,200 via eGovPay", false)
            ],
            Location);

        return Task.FromResult(record);
    }

    public Task<TowMapLocation> GetMapLocationAsync(
        string towRecordId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /towing/records/{towRecordId}/map.
        return Task.FromResult(Location);
    }

    public Task<TowRecordDetails> GetTowRecordDetailsAsync(
        string towRecordId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /towing/records/{towRecordId}/details.
        return Task.FromResult(new TowRecordDetails(
            towRecordId,
            "HTLK-2026-471829",
            "ABC 1234",
            "2022 Toyota Vios\nSilver · Sedan",
            "AWAITING PAYMENT",
            "July 21, 2026\n10:00 AM",
            "No Parking Zone Violation",
            "MMDA Ord. 22-01, Sec. 5(b)",
            "P/CPL. J. Santos",
            "Ayala Ave. Makati City",
            "MMDA Compound - Bicutan",
            700m,
            500m,
            [
                new("Towed", true, false),
                new("Impounded", true, false),
                new("Awaiting\nPayment", false, true),
                new("Paid", false, false),
                new("Ready for\nRelease", false, false),
                new("Released", false, false)
            ]));
    }

    public Task<TowRoute> GetTowRouteAsync(
        string towRecordId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /towing/records/{towRecordId}/route.
        return Task.FromResult(new TowRoute(
            14.5547,
            121.0244,
            "Ayala Ave. cor. Paseo de Roxas",
            "Makati City",
            "15 min",
            "6.2 km",
            Location));
    }

    public Task<PhotoEvidence> GetPhotoEvidenceAsync(
        string towRecordId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /towing/records/{towRecordId}/evidence.
        // TODO storage: Replace these remote placeholders with signed evidence image URLs.
        return Task.FromResult(new PhotoEvidence(
            towRecordId,
            "HTLK-2026-471829",
            "ABC 1234",
            "2022 Toyota Vios\nSilver · Sedan",
            "AWAITING PAYMENT",
            "July 21, 2026\n10:00 AM",
            "July 21, 2026 - 9:00 AM",
            "P/CPL. J. Santos",
            "Ayala Ave. Makati City",
            "No Parking Zone Violation",
            [
                "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?auto=format&fit=crop&w=1200&q=85",
                "https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&w=1200&q=85",
                "https://images.unsplash.com/photo-1494976388531-d1058494cdd8?auto=format&fit=crop&w=1200&q=85"
            ]));
    }

    public Task<ReleaseDetails> GetReleaseDetailsAsync(
        string towRecordId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /towing/records/{towRecordId}/release-details.
        return Task.FromResult(new ReleaseDetails(
            towRecordId,
            "HTLK-2026-471829",
            "MMDA Compound - Bicutan",
            "Doña Soledad Ave., Bicutan, Taguig City",
            "Monday - Friday",
            "9:00 AM - 4:00 PM",
            Location,
            [
                new("Proof of Payment", "Full payment of towing and storage fees."),
                new("Valid Government ID", "Any valid ID of the registered owner."),
                new("Original OR/CR", "Vehicle registration document."),
                new("Vehicle Keys", "Your vehicle keys for turnover."),
                new("Authorization Letter (if representative)", "Signed authorization and valid ID of representative")
            ]));
    }

    public Task StartPaymentAsync(
        string towRecordId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with POST /towing/records/{towRecordId}/payments.
        return Task.CompletedTask;
    }

    public Task<VehicleStatusTracking> GetVehicleStatusAsync(
        string towRecordId,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /towing/records/{towRecordId}/status-history.
        // These placeholder states can later be populated by live tow and payment events.
        var tracking = towRecordId == "placeholder-tow-record-id-2"
            ? new VehicleStatusTracking(
                towRecordId,
                "HTLK-2026-481021",
                "DEF 5678",
                "2023 Toyota Vios\nSilver · Sedan",
                "IMPOUNDED",
                "June 25, 2026\n10:45 AM",
                [
                    new("TOWED", "Vehicle has been towed.", "June 25, 2026\n10:45 AM", true, false, true),
                    new("IMPOUNDED", "Vehicle has been received\nat the impound facility", string.Empty, false, true, true),
                    new("AWAITING PAYMENT", "Please settle the applicable fees to proceed.", "--", false, false, true),
                    new("PAID", "Payment confirmed.", "--", false, false, true),
                    new("READY FOR RELEASE", "Vehicle is ready to be released.", "--", false, false, true),
                    new("RELEASED", "Vehicle has been released to the owner.", "--", false, false, false)
                ])
            : new VehicleStatusTracking(
                towRecordId,
                "HTLK-2026-471829",
                "ABC 1234",
                "2022 Toyota Vios\nSilver · Sedan",
                "AWAITING PAYMENT",
                "July 21, 2026\n10:00 AM",
                [
                    new("TOWED", "Vehicle has been towed.", "July 21, 2026\n10:00 AM", true, false, true),
                    new("IMPOUNDED", "Vehicle has been received\nat the impound facility", "July 21, 2026\n10:00 AM", true, false, true),
                    new("AWAITING PAYMENT", "Please settle the applicable fees to proceed.", string.Empty, false, true, true),
                    new("PAID", "Payment confirmed.", "--", false, false, true),
                    new("READY FOR RELEASE", "Vehicle is ready to be released.", "--", false, false, true),
                    new("RELEASED", "Vehicle has been released to the owner.", "--", false, false, false)
                ]);

        return Task.FromResult(tracking);
    }
}

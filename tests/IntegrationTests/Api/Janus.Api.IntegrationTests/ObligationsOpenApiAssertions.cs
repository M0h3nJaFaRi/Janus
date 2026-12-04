using System.Text.Json;

namespace Janus.Api.IntegrationTests;

internal static class ObligationsOpenApiAssertions
{
    internal static readonly string[] RequiredPaths =
    [
        "/api/v1/ledgers/{ledgerId}/obligations/installment-plans",
        "/api/v1/ledgers/{ledgerId}/obligations/installment-plans/{obligationId}",
        "/api/v1/ledgers/{ledgerId}/obligations/installment-plans/{obligationId}/installments/{installmentId}/mark-due",
        "/api/v1/ledgers/{ledgerId}/obligations/installment-plans/{obligationId}/installments/{installmentId}/mark-overdue",
        "/api/v1/ledgers/{ledgerId}/obligations/installment-plans/{obligationId}/installments/{installmentId}/pay",
        "/api/v1/ledgers/{ledgerId}/obligations/issued-cheques",
        "/api/v1/ledgers/{ledgerId}/obligations/issued-cheques/{obligationId}",
        "/api/v1/ledgers/{ledgerId}/obligations/issued-cheques/bulk-series",
        "/api/v1/ledgers/{ledgerId}/obligations/received-cheques",
        "/api/v1/ledgers/{ledgerId}/obligations/received-cheques/{obligationId}",
        "/api/v1/ledgers/{ledgerId}/obligations/promissory-notes",
        "/api/v1/ledgers/{ledgerId}/obligations/bank-guarantees",
        "/api/v1/ledgers/{ledgerId}/obligations/cheque-books",
        "/api/v1/ledgers/{ledgerId}/obligations/utility-bills",
        "/api/v1/ledgers/{ledgerId}/obligations/subscriptions",
        "/api/v1/ledgers/{ledgerId}/obligations/insurance-policies",
        "/api/v1/ledgers/{ledgerId}/obligations/{obligationId}/reminders",
        "/api/v1/ledgers/{ledgerId}/obligations/ras-giri",
        "/api/v1/ledgers/{ledgerId}/obligations/ras-giri/selected",
        "/api/v1/ledgers/{ledgerId}/cash-flow/forecast",
        "/api/v1/ledgers/{ledgerId}/platform/notification-outbox",
    ];

    internal static readonly string[] RequiredSchemaTokens =
    [
        "Janus.Application.Contracts.Obligations.ObligationDirectionApi",
        "Janus.Application.Contracts.Obligations.CashFlow.RasGiriSelectedRequest",
        "Janus.Application.Contracts.Obligations.Reminders.PutObligationReminderScheduleRequest",
        "Janus.Application.Contracts.Obligations.CreateInstallmentPlan.CreateInstallmentPlanRequest",
    ];

    internal static void AssertDocument(JsonDocument document)
    {
        var paths = document.RootElement.GetProperty("paths");
        foreach (var expected in RequiredPaths)
        {
            Assert.True(paths.TryGetProperty(expected, out _), $"OpenAPI missing path: {expected}");
        }

        var raw = document.RootElement.GetRawText();
        foreach (var schemaToken in RequiredSchemaTokens)
        {
            Assert.Contains(schemaToken, raw, StringComparison.Ordinal);
        }

        var direction = document.RootElement
            .GetProperty("components")
            .GetProperty("schemas")
            .GetProperty("Janus.Application.Contracts.Obligations.ObligationDirectionApi");
        Assert.Equal(JsonValueKind.Array, direction.GetProperty("enum").ValueKind);

        Assert.Contains("\"Idempotency-Key\"", raw, StringComparison.Ordinal);
        Assert.Contains("\"400\"", raw, StringComparison.Ordinal);
        Assert.Contains("\"Obligations\"", raw, StringComparison.Ordinal);
    }
}
using Janus.Application.Contracts.Platform.Webhooks;
using Janus.Application.Platform;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Repository;
using Janus.Application.Contracts.Persistence;
using Xunit;
namespace Janus.Application.UnitTests.Platform;

public sealed class EnqueueWebhookIdempotencyTests
{
    [Fact]
    public async Task Enqueue_returns_existing_when_delivery_id_already_present()
    {
        var ledgerId = Guid.CreateVersion7();
        var subscriptionId = Guid.CreateVersion7();
        var deliveryId = Guid.CreateVersion7();

        var subscription = WebhookSubscription.Create(subscriptionId, ledgerId, "n", "https://example.com/hook", "secret");
        var existingMessage = WebhookOutboxMessage.Enqueue(
            Guid.CreateVersion7(),
            ledgerId,
            subscriptionId,
            "test.event",
            """{"x":1}""",
            deliveryId);

        var handler = new EnqueueWebhookOutboxMessageCommandHandler(
            new FakeSubscriptionRepo(subscription),
            new FakeOutboxRepo(existingMessage),
            new FakeUnitOfWork());

        var dto = await handler.HandleAsync(
            new EnqueueWebhookOutboxMessageCommand(ledgerId, subscriptionId, "test.event", """{"x":1}""", deliveryId, Guid.CreateVersion7()),
            CancellationToken.None);

        Assert.Equal(deliveryId, dto.DeliveryId);
        Assert.Equal(existingMessage.Id, dto.Id);
    }

    private sealed class FakeSubscriptionRepo(WebhookSubscription row) : IWebhookSubscriptionRepository
    {
        public Task<WebhookSubscription?> GetByIdAsync(Guid ledgerId, Guid subscriptionId, CancellationToken cancellationToken = default) =>
            Task.FromResult<WebhookSubscription?>(row);

        public Task AddAsync(WebhookSubscription subscription, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<WebhookSubscription?> GetByIdForUpdateAsync(Guid ledgerId, Guid subscriptionId, CancellationToken cancellationToken = default) =>
            GetByIdAsync(ledgerId, subscriptionId, cancellationToken);

        public Task<IReadOnlyList<WebhookSubscription>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<WebhookSubscription>>([row]);
    }

    private sealed class FakeOutboxRepo(WebhookOutboxMessage existing) : IWebhookOutboxRepository
    {
        public Task<WebhookOutboxMessage?> GetByDeliveryIdAsync(Guid deliveryId, CancellationToken cancellationToken = default) =>
            Task.FromResult(deliveryId == existing.DeliveryId ? existing : null);

        public Task AddAsync(WebhookOutboxMessage message, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Should not add when duplicate delivery id.");

        public Task<WebhookOutboxMessage?> GetByIdForUpdateAsync(Guid ledgerId, Guid messageId, CancellationToken cancellationToken = default) =>
            Task.FromResult<WebhookOutboxMessage?>(null);

        public Task<IReadOnlyList<WebhookOutboxMessage>> ListDueForDispatchAsync(DateTimeOffset asOfUtc, int take, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<WebhookOutboxMessage>>([]);

        public Task<IReadOnlyList<WebhookOutboxMessage>> ListForLedgerAsync(Guid ledgerId, int take, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<WebhookOutboxMessage>>([]);
    }

    private sealed class FakeUnitOfWork : IJanusUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);
    }
}
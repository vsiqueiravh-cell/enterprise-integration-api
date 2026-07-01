using System.Text.Json;
using EnterpriseIntegration.Application.Abstractions;
using EnterpriseIntegration.Application.IntegrationJobs;
using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.UnitTests.Application;

public sealed class IntegrationJobServiceTests
{
    [Fact]
    public async Task CreateAsync_PersistsPendingJobAndCachesResponse()
    {
        var repository = new InMemoryIntegrationJobRepository();
        var cache = new InMemoryIntegrationCache();
        var publisher = new RecordingIntegrationEventPublisher();
        var clock = new FixedClock(new DateTimeOffset(2026, 7, 1, 12, 0, 0, TimeSpan.Zero));
        var service = CreateService(repository, cache, publisher, clock);
        var request = CreateValidRequest();

        var response = await service.CreateAsync(request, CancellationToken.None);

        Assert.Equal(IntegrationJobStatus.Pending, response.Status);
        Assert.Single(repository.Items);
        Assert.NotNull(await cache.GetJobAsync(response.Id, CancellationToken.None));
        Assert.Empty(publisher.PublishedEvents);
    }

    [Fact]
    public async Task DispatchAsync_PublishesEventAndUpdatesJobStatus()
    {
        var createdAt = new DateTimeOffset(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);
        var dispatchedAt = createdAt.AddMinutes(5);
        var repository = new InMemoryIntegrationJobRepository();
        var cache = new InMemoryIntegrationCache();
        var publisher = new RecordingIntegrationEventPublisher();
        var service = CreateService(repository, cache, publisher, new FixedClock(dispatchedAt));
        var job = IntegrationJob.Create(
            EnterpriseSystem.Dynamics365,
            EnterpriseSystem.Sap,
            IntegrationEntityType.Invoice,
            """{"invoiceId":"INV-55"}""",
            "victor",
            createdAt);

        await repository.AddAsync(job, CancellationToken.None);

        var response = await service.DispatchAsync(job.Id, CancellationToken.None);

        Assert.Equal(IntegrationJobStatus.Dispatched, response.Status);
        Assert.Single(publisher.PublishedEvents);
        Assert.Equal(job.CorrelationId, publisher.PublishedEvents[0].CorrelationId);
        Assert.Equal(dispatchedAt, response.DispatchedAt);
    }

    private static IntegrationJobService CreateService(
        InMemoryIntegrationJobRepository repository,
        InMemoryIntegrationCache cache,
        RecordingIntegrationEventPublisher publisher,
        IClock clock)
    {
        return new IntegrationJobService(
            clock,
            cache,
            publisher,
            repository,
            new NoOpUnitOfWork(),
            new CreateIntegrationJobRequestValidator());
    }

    private static CreateIntegrationJobRequest CreateValidRequest()
    {
        using var document = JsonDocument.Parse("""{"salesOrderNumber":"SO-100045"}""");
        return new CreateIntegrationJobRequest(
            EnterpriseSystem.Dynamics365,
            EnterpriseSystem.Sap,
            IntegrationEntityType.SalesOrder,
            document.RootElement.Clone(),
            "victor");
    }

    private sealed class FixedClock : IClock
    {
        public FixedClock(DateTimeOffset utcNow)
        {
            UtcNow = utcNow;
        }

        public DateTimeOffset UtcNow { get; }
    }

    private sealed class InMemoryIntegrationCache : IIntegrationCache
    {
        private readonly Dictionary<Guid, IntegrationJobResponse> _items = [];

        public Task<IntegrationJobResponse?> GetJobAsync(Guid id, CancellationToken cancellationToken)
        {
            _items.TryGetValue(id, out var job);
            return Task.FromResult(job);
        }

        public Task RemoveJobAsync(Guid id, CancellationToken cancellationToken)
        {
            _items.Remove(id);
            return Task.CompletedTask;
        }

        public Task SetJobAsync(IntegrationJobResponse job, CancellationToken cancellationToken)
        {
            _items[job.Id] = job;
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryIntegrationJobRepository : IIntegrationJobRepository
    {
        public List<IntegrationJob> Items { get; } = [];

        public Task AddAsync(IntegrationJob integrationJob, CancellationToken cancellationToken)
        {
            Items.Add(integrationJob);
            return Task.CompletedTask;
        }

        public Task<IntegrationJob?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(Items.SingleOrDefault(job => job.Id == id));
        }

        public Task<IReadOnlyCollection<IntegrationJob>> SearchAsync(
            IntegrationJobSearchCriteria criteria,
            CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyCollection<IntegrationJob>>(Items);
        }
    }

    private sealed class NoOpUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(1);
        }
    }

    private sealed class RecordingIntegrationEventPublisher : IIntegrationEventPublisher
    {
        public List<IntegrationJobDispatchedEvent> PublishedEvents { get; } = [];

        public Task PublishAsync(IntegrationJobDispatchedEvent integrationEvent, CancellationToken cancellationToken)
        {
            PublishedEvents.Add(integrationEvent);
            return Task.CompletedTask;
        }
    }
}

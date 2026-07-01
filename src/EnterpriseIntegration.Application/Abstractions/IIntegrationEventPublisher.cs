using EnterpriseIntegration.Application.IntegrationJobs;

namespace EnterpriseIntegration.Application.Abstractions;

public interface IIntegrationEventPublisher
{
    Task PublishAsync(IntegrationJobDispatchedEvent integrationEvent, CancellationToken cancellationToken);
}

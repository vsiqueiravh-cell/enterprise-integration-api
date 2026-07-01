using EnterpriseIntegration.Application.IntegrationJobs;

namespace EnterpriseIntegration.Application.Abstractions;

public interface IIntegrationCache
{
    Task<IntegrationJobResponse?> GetJobAsync(Guid id, CancellationToken cancellationToken);

    Task SetJobAsync(IntegrationJobResponse job, CancellationToken cancellationToken);

    Task RemoveJobAsync(Guid id, CancellationToken cancellationToken);
}

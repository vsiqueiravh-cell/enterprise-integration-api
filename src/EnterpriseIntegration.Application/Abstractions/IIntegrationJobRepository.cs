using EnterpriseIntegration.Application.IntegrationJobs;
using EnterpriseIntegration.Domain.Entities;

namespace EnterpriseIntegration.Application.Abstractions;

public interface IIntegrationJobRepository
{
    Task AddAsync(IntegrationJob integrationJob, CancellationToken cancellationToken);

    Task<IntegrationJob?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<IntegrationJob>> SearchAsync(IntegrationJobSearchCriteria criteria, CancellationToken cancellationToken);
}

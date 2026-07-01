namespace EnterpriseIntegration.Application.IntegrationJobs;

public interface IIntegrationJobService
{
    Task<IntegrationJobResponse> CreateAsync(CreateIntegrationJobRequest request, CancellationToken cancellationToken);

    Task<IntegrationJobResponse> DispatchAsync(Guid id, CancellationToken cancellationToken);

    Task<IntegrationJobResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<IntegrationJobResponse>> SearchAsync(IntegrationJobSearchCriteria criteria, CancellationToken cancellationToken);
}

using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.Application.IntegrationJobs;

public sealed record IntegrationJobSearchCriteria(
    EnterpriseSystem? SourceSystem,
    EnterpriseSystem? TargetSystem,
    IntegrationEntityType? EntityType,
    IntegrationJobStatus? Status,
    int Page,
    int PageSize)
{
    public int Skip => (Math.Max(Page, 1) - 1) * Math.Clamp(PageSize, 1, 100);

    public int Take => Math.Clamp(PageSize, 1, 100);
}

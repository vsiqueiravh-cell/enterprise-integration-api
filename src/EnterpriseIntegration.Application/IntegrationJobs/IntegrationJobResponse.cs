using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.Application.IntegrationJobs;

public sealed record IntegrationJobResponse(
    Guid Id,
    string CorrelationId,
    EnterpriseSystem SourceSystem,
    EnterpriseSystem TargetSystem,
    IntegrationEntityType EntityType,
    IntegrationJobStatus Status,
    string Payload,
    string RequestedBy,
    DateTimeOffset CreatedAt,
    DateTimeOffset? DispatchedAt,
    DateTimeOffset? CompletedAt,
    string? FailureReason)
{
    public static IntegrationJobResponse FromEntity(IntegrationJob integrationJob)
    {
        return new IntegrationJobResponse(
            integrationJob.Id,
            integrationJob.CorrelationId,
            integrationJob.SourceSystem,
            integrationJob.TargetSystem,
            integrationJob.EntityType,
            integrationJob.Status,
            integrationJob.Payload,
            integrationJob.RequestedBy,
            integrationJob.CreatedAt,
            integrationJob.DispatchedAt,
            integrationJob.CompletedAt,
            integrationJob.FailureReason);
    }
}

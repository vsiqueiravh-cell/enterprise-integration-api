using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.Application.IntegrationJobs;

public sealed record IntegrationJobDispatchedEvent(
    Guid JobId,
    string CorrelationId,
    EnterpriseSystem SourceSystem,
    EnterpriseSystem TargetSystem,
    IntegrationEntityType EntityType,
    string Payload,
    DateTimeOffset DispatchedAt);

using EnterpriseIntegration.Domain.Common;
using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.Domain.Entities;

public sealed class IntegrationJob
{
    private readonly List<IntegrationAuditEntry> _auditTrail = [];

    private IntegrationJob()
    {
        CorrelationId = string.Empty;
        Payload = "{}";
        RequestedBy = string.Empty;
    }

    private IntegrationJob(
        EnterpriseSystem sourceSystem,
        EnterpriseSystem targetSystem,
        IntegrationEntityType entityType,
        string payload,
        string requestedBy,
        DateTimeOffset createdAt)
    {
        if (sourceSystem == targetSystem)
        {
            throw new DomainException("Source and target systems must be different.");
        }

        Id = Guid.NewGuid();
        CorrelationId = $"int-{createdAt:yyyyMMddHHmmss}-{Id:N}"[..37];
        SourceSystem = sourceSystem;
        TargetSystem = targetSystem;
        EntityType = entityType;
        Payload = string.IsNullOrWhiteSpace(payload) ? "{}" : payload;
        RequestedBy = string.IsNullOrWhiteSpace(requestedBy) ? "system" : requestedBy.Trim();
        Status = IntegrationJobStatus.Pending;
        CreatedAt = createdAt;

        AddAuditEntry(Status, "Integration job created.", createdAt);
    }

    public Guid Id { get; private set; }
    public string CorrelationId { get; private set; }
    public EnterpriseSystem SourceSystem { get; private set; }
    public EnterpriseSystem TargetSystem { get; private set; }
    public IntegrationEntityType EntityType { get; private set; }
    public string Payload { get; private set; }
    public string RequestedBy { get; private set; }
    public IntegrationJobStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? DispatchedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public string? FailureReason { get; private set; }
    public IReadOnlyCollection<IntegrationAuditEntry> AuditTrail => _auditTrail.AsReadOnly();

    public static IntegrationJob Create(
        EnterpriseSystem sourceSystem,
        EnterpriseSystem targetSystem,
        IntegrationEntityType entityType,
        string payload,
        string requestedBy,
        DateTimeOffset createdAt)
    {
        return new IntegrationJob(sourceSystem, targetSystem, entityType, payload, requestedBy, createdAt);
    }

    public void MarkDispatched(DateTimeOffset dispatchedAt)
    {
        if (Status != IntegrationJobStatus.Pending)
        {
            throw new DomainException("Only pending integration jobs can be dispatched.");
        }

        Status = IntegrationJobStatus.Dispatched;
        DispatchedAt = dispatchedAt;
        AddAuditEntry(Status, "Integration message published to the event bus.", dispatchedAt);
    }

    public void MarkProcessed(DateTimeOffset completedAt)
    {
        if (Status is not IntegrationJobStatus.Dispatched)
        {
            throw new DomainException("Only dispatched integration jobs can be marked as processed.");
        }

        Status = IntegrationJobStatus.Processed;
        CompletedAt = completedAt;
        FailureReason = null;
        AddAuditEntry(Status, "Integration job processed by the downstream system.", completedAt);
    }

    public void MarkFailed(string failureReason, DateTimeOffset failedAt)
    {
        if (Status is IntegrationJobStatus.Processed)
        {
            throw new DomainException("Processed integration jobs cannot be marked as failed.");
        }

        Status = IntegrationJobStatus.Failed;
        FailureReason = string.IsNullOrWhiteSpace(failureReason)
            ? "Unknown integration failure."
            : failureReason.Trim();
        CompletedAt = failedAt;
        AddAuditEntry(Status, FailureReason, failedAt);
    }

    private void AddAuditEntry(IntegrationJobStatus status, string message, DateTimeOffset createdAt)
    {
        _auditTrail.Add(new IntegrationAuditEntry(Id, status, message, createdAt));
    }
}

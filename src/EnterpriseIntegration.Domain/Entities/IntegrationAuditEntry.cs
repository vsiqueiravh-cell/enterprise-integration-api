using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.Domain.Entities;

public sealed class IntegrationAuditEntry
{
    private IntegrationAuditEntry()
    {
        Message = string.Empty;
    }

    public IntegrationAuditEntry(Guid integrationJobId, IntegrationJobStatus status, string message, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        IntegrationJobId = integrationJobId;
        Status = status;
        Message = string.IsNullOrWhiteSpace(message) ? "Status changed." : message.Trim();
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public Guid IntegrationJobId { get; private set; }
    public IntegrationJobStatus Status { get; private set; }
    public string Message { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}

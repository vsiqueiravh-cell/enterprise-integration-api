using EnterpriseIntegration.Domain.Common;
using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.UnitTests.Domain;

public sealed class IntegrationJobTests
{
    [Fact]
    public void Create_RejectsSameSourceAndTargetSystem()
    {
        var exception = Assert.Throws<DomainException>(() =>
            IntegrationJob.Create(
                EnterpriseSystem.Dynamics365,
                EnterpriseSystem.Dynamics365,
                IntegrationEntityType.Customer,
                "{}",
                "victor",
                DateTimeOffset.UtcNow));

        Assert.Equal("Source and target systems must be different.", exception.Message);
    }

    [Fact]
    public void MarkDispatched_MovesPendingJobToDispatched()
    {
        var createdAt = new DateTimeOffset(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);
        var dispatchedAt = createdAt.AddMinutes(2);
        var job = IntegrationJob.Create(
            EnterpriseSystem.Dynamics365,
            EnterpriseSystem.Sap,
            IntegrationEntityType.SalesOrder,
            """{"salesOrderNumber":"SO-100045"}""",
            "victor",
            createdAt);

        job.MarkDispatched(dispatchedAt);

        Assert.Equal(IntegrationJobStatus.Dispatched, job.Status);
        Assert.Equal(dispatchedAt, job.DispatchedAt);
        Assert.Equal(2, job.AuditTrail.Count);
    }
}

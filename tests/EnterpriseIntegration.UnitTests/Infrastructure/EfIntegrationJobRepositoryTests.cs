using EnterpriseIntegration.Application.IntegrationJobs;
using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Enums;
using EnterpriseIntegration.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseIntegration.UnitTests.Infrastructure;

public sealed class EfIntegrationJobRepositoryTests
{
    [Fact]
    public async Task SearchAsync_AppliesFiltersAndPagination()
    {
        var options = new DbContextOptionsBuilder<IntegrationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        await using var dbContext = new IntegrationDbContext(options);
        var repository = new EfIntegrationJobRepository(dbContext);

        await repository.AddAsync(CreateJob(EnterpriseSystem.Dynamics365, EnterpriseSystem.Sap), CancellationToken.None);
        await repository.AddAsync(CreateJob(EnterpriseSystem.Crm, EnterpriseSystem.Erp), CancellationToken.None);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var result = await repository.SearchAsync(
            new IntegrationJobSearchCriteria(
                EnterpriseSystem.Dynamics365,
                EnterpriseSystem.Sap,
                null,
                IntegrationJobStatus.Pending,
                Page: 1,
                PageSize: 10),
            CancellationToken.None);

        var job = Assert.Single(result);
        Assert.Equal(EnterpriseSystem.Dynamics365, job.SourceSystem);
        Assert.Equal(EnterpriseSystem.Sap, job.TargetSystem);
    }

    private static IntegrationJob CreateJob(EnterpriseSystem sourceSystem, EnterpriseSystem targetSystem)
    {
        return IntegrationJob.Create(
            sourceSystem,
            targetSystem,
            IntegrationEntityType.Customer,
            """{"customerAccount":"C-00991"}""",
            "victor",
            DateTimeOffset.UtcNow);
    }
}

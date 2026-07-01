using EnterpriseIntegration.Application.Abstractions;
using EnterpriseIntegration.Application.IntegrationJobs;
using EnterpriseIntegration.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseIntegration.Infrastructure.Persistence;

public sealed class EfIntegrationJobRepository : IIntegrationJobRepository
{
    private readonly IntegrationDbContext _dbContext;

    public EfIntegrationJobRepository(IntegrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(IntegrationJob integrationJob, CancellationToken cancellationToken)
    {
        return _dbContext.IntegrationJobs.AddAsync(integrationJob, cancellationToken).AsTask();
    }

    public Task<IntegrationJob?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.IntegrationJobs
            .Include(job => job.AuditTrail)
            .FirstOrDefaultAsync(job => job.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<IntegrationJob>> SearchAsync(
        IntegrationJobSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.IntegrationJobs.AsNoTracking();

        if (criteria.SourceSystem is not null)
        {
            query = query.Where(job => job.SourceSystem == criteria.SourceSystem);
        }

        if (criteria.TargetSystem is not null)
        {
            query = query.Where(job => job.TargetSystem == criteria.TargetSystem);
        }

        if (criteria.EntityType is not null)
        {
            query = query.Where(job => job.EntityType == criteria.EntityType);
        }

        if (criteria.Status is not null)
        {
            query = query.Where(job => job.Status == criteria.Status);
        }

        return await query
            .OrderByDescending(job => job.CreatedAt)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToArrayAsync(cancellationToken);
    }
}

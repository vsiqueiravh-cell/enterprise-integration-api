using EnterpriseIntegration.Application.Abstractions;
using EnterpriseIntegration.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseIntegration.Infrastructure.Persistence;

public sealed class IntegrationDbContext : DbContext, IUnitOfWork
{
    public IntegrationDbContext(DbContextOptions<IntegrationDbContext> options)
        : base(options)
    {
    }

    public DbSet<IntegrationJob> IntegrationJobs => Set<IntegrationJob>();

    public DbSet<IntegrationAuditEntry> IntegrationAuditEntries => Set<IntegrationAuditEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IntegrationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}

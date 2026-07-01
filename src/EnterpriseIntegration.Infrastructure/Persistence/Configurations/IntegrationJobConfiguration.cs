using EnterpriseIntegration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseIntegration.Infrastructure.Persistence.Configurations;

public sealed class IntegrationJobConfiguration : IEntityTypeConfiguration<IntegrationJob>
{
    public void Configure(EntityTypeBuilder<IntegrationJob> builder)
    {
        builder.ToTable("integration_jobs");

        builder.HasKey(job => job.Id);

        builder.Property(job => job.CorrelationId)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(job => job.SourceSystem)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(job => job.TargetSystem)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(job => job.EntityType)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(job => job.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(job => job.Payload)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(job => job.RequestedBy)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(job => job.FailureReason)
            .HasMaxLength(600);

        builder.HasIndex(job => job.CorrelationId)
            .IsUnique();

        builder.HasIndex(job => new { job.SourceSystem, job.TargetSystem, job.Status });

        builder.HasMany(job => job.AuditTrail)
            .WithOne()
            .HasForeignKey(entry => entry.IntegrationJobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(job => job.AuditTrail)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

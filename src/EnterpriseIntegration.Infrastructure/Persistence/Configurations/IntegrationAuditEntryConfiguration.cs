using EnterpriseIntegration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseIntegration.Infrastructure.Persistence.Configurations;

public sealed class IntegrationAuditEntryConfiguration : IEntityTypeConfiguration<IntegrationAuditEntry>
{
    public void Configure(EntityTypeBuilder<IntegrationAuditEntry> builder)
    {
        builder.ToTable("integration_audit_entries");

        builder.HasKey(entry => entry.Id);

        builder.Property(entry => entry.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entry => entry.Message)
            .HasMaxLength(600)
            .IsRequired();

        builder.Property(entry => entry.CreatedAt)
            .IsRequired();

        builder.HasIndex(entry => entry.IntegrationJobId);
    }
}

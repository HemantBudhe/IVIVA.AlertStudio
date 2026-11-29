using IVIVA.Alerts.Domain.AlertDefinitions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Persistence.Configurations
{
    public sealed class AlertDefinitionConfiguration
    : IEntityTypeConfiguration<AlertDefinition>
    {
        public void Configure(
            EntityTypeBuilder<AlertDefinition> builder)
        {
            builder.ToTable("AlertDefinitions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.AlertCode)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.AlertName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            builder.Property(x => x.PriorityId)
                .IsRequired();

            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.TenantId)
                .IsRequired();

            builder.Property(x => x.CreatedOnUtc)
                .IsRequired();

            builder.Property(x => x.CreatedBy)
                .IsRequired();

            builder.HasIndex(x => new { x.TenantId, x.AlertCode })
                .IsUnique();

            builder.HasMany(x => x.WorkflowSteps)
                .WithOne()
                .HasForeignKey("AlertDefinitionId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Actions)
                .WithOne()
                .HasForeignKey("AlertDefinitionId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.WorkflowSteps)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Navigation(x => x.Actions)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}

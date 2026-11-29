using IVIVA.Alerts.Domain.AlertInstances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Persistence.Configurations
{
    public sealed class AlertInstanceConfiguration
    : IEntityTypeConfiguration<AlertInstance>
    {
        public void Configure(
            EntityTypeBuilder<AlertInstance> builder)
        {
            builder.ToTable("AlertInstances");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.AlertCode)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.OwnerUserId);

            builder.Property(x => x.CurrentStepNo)
                .IsRequired();

            builder.Property(x => x.CurrentGroupNo)
                .IsRequired();

            builder.Property(x => x.TenantId)
                .IsRequired();

            builder.Property(x => x.CreatedOnUtc)
                .IsRequired();

            builder.Property(x => x.CreatedBy)
                .IsRequired();

            builder.HasIndex(x => new { x.TenantId, x.AlertCode });

            builder.HasMany(x => x.Recipients)
                .WithOne()
                .HasForeignKey("AlertInstanceId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Recipients)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}

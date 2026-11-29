using IVIVA.Alerts.Domain.AlertInstances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Persistence.Configurations
{
    public sealed class AlertHistoryConfiguration
        : IEntityTypeConfiguration<AlertHistory>
    {
        public void Configure(
            EntityTypeBuilder<AlertHistory> builder)
        {
            builder.ToTable("AlertHistories");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.EventType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.PerformedByUserId);

            builder.Property(x => x.OccurredOnUtc)
                .IsRequired();
        }
    }
}

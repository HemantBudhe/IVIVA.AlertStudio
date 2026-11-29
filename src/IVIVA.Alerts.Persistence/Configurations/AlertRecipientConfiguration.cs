using IVIVA.Alerts.Domain.AlertInstances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Persistence.Configurations
{
    public sealed class AlertRecipientConfiguration
        : IEntityTypeConfiguration<AlertRecipient>
    {
        public void Configure(
            EntityTypeBuilder<AlertRecipient> builder)
        {
            builder.ToTable("AlertRecipients");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId)
                .IsRequired();

            builder.Property(x => x.IsOwner)
                .IsRequired();

            builder.HasIndex("AlertInstanceId", "UserId")
                .IsUnique();
        }
    }
}

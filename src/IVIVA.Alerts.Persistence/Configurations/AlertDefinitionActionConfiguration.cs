using IVIVA.Alerts.Domain.AlertDefinitions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Persistence.Configurations
{
    public sealed class AlertDefinitionActionConfiguration
        : IEntityTypeConfiguration<AlertDefinitionAction>
    {
        public void Configure(
            EntityTypeBuilder<AlertDefinitionAction> builder)
        {
            builder.ToTable("AlertDefinitionActions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ActionId)
                .IsRequired();

            builder.Property(x => x.DisplayOrder)
                .IsRequired();

            builder.HasIndex("AlertDefinitionId", "DisplayOrder")
                .IsUnique();
        }
    }
}

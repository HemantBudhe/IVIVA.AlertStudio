using IVIVA.Alerts.Domain.AlertDefinitions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Persistence.Configurations
{
    public sealed class WorkflowStepConfiguration
    : IEntityTypeConfiguration<WorkflowStep>
    {
        public void Configure(
            EntityTypeBuilder<WorkflowStep> builder)
        {
            builder.ToTable("WorkflowSteps");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.StepNo)
                .IsRequired();

            builder.Property(x => x.StepGroupNo)
                .IsRequired();

            builder.Property(x => x.RecipientType)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.RecipientCode)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.EscalationMode)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.TimeoutMinutes)
                .IsRequired();

            builder.HasIndex("AlertDefinitionId", "StepNo")
                .IsUnique();
        }
    }
}

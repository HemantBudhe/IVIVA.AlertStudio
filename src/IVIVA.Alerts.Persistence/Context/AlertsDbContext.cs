using IVIVA.Alerts.Domain.AlertDefinitions;
using IVIVA.Alerts.Domain.AlertInstances;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace IVIVA.Alerts.Persistence.Context
{
    public sealed class AlertsDbContext : DbContext
    {
        public AlertsDbContext(
            DbContextOptions<AlertsDbContext> options)
            : base(options)
        {
        }

        public DbSet<AlertDefinition> AlertDefinitions
            => Set<AlertDefinition>();

        public DbSet<WorkflowStep> WorkflowSteps
            => Set<WorkflowStep>();

        public DbSet<AlertDefinitionAction> AlertDefinitionActions
            => Set<AlertDefinitionAction>();

        public DbSet<AlertInstance> AlertInstances
            => Set<AlertInstance>();

        public DbSet<AlertRecipient> AlertRecipients
            => Set<AlertRecipient>();

        public DbSet<AlertHistory> AlertHistories
            => Set<AlertHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AlertsDbContext).Assembly);
        }
    }
}

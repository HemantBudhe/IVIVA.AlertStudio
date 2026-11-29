using IVIVA.Alerts.Domain.AlertDefinitions;
using IVIVA.Alerts.Domain.Interfaces;
using IVIVA.Alerts.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Persistence.Repositories
{
    internal sealed class AlertDefinitionRepository
    : IAlertDefinitionRepository
    {
        private readonly AlertsDbContext _context;

        public AlertDefinitionRepository(AlertsDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            AlertDefinition alertDefinition,
            CancellationToken cancellationToken)
        {
            await _context.AlertDefinitions.AddAsync(
                alertDefinition,
                cancellationToken);
        }

        public async Task<AlertDefinition?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            return await _context.AlertDefinitions
                .Include(x => x.WorkflowSteps)
                .Include(x => x.Actions)
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }
    }
}

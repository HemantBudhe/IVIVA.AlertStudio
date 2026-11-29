using IVIVA.Alerts.Domain.AlertInstances;
using IVIVA.Alerts.Domain.Interfaces;
using IVIVA.Alerts.Persistence.Context;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Persistence.Repositories
{
    internal sealed class AlertInstanceRepository
    : IAlertInstanceRepository
    {
        private readonly AlertsDbContext _context;

        public AlertInstanceRepository(AlertsDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            AlertInstance alertInstance,
            CancellationToken cancellationToken)
        {
            await _context.AlertInstances.AddAsync(
                alertInstance,
                cancellationToken);
        }

        public async Task<AlertInstance?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            return await _context.AlertInstances
                .Include(x => x.Recipients)
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }
    }
}

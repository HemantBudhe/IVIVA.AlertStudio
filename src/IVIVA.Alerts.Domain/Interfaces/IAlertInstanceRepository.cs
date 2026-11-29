using IVIVA.Alerts.Domain.AlertInstances;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.Interfaces
{
    public interface IAlertInstanceRepository
    {
        Task AddAsync(
            AlertInstance alertInstance,
            CancellationToken cancellationToken);

        Task<AlertInstance?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);
    }
}

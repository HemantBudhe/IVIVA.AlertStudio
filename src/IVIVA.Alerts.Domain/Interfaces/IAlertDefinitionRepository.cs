using IVIVA.Alerts.Domain.AlertDefinitions;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.Interfaces
{
    public interface IAlertDefinitionRepository
    {
        Task AddAsync(
            AlertDefinition alertDefinition,
            CancellationToken cancellationToken);

        Task<AlertDefinition?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);
    }
}

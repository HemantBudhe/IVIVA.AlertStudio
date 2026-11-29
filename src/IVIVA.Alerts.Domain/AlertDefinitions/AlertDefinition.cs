using IVIVA.Alerts.Domain.Common;
using IVIVA.Alerts.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.AlertDefinitions
{
    public class AlertDefinition : AggregateRoot
    {
        private readonly List<WorkflowStep> _workflowSteps = [];
        private readonly List<AlertDefinitionAction> _actions = [];

        public string AlertCode { get; private set; } = null!;

        public string AlertName { get; private set; } = null!;

        public string Description { get; private set; } = null!;

        public long PriorityId { get; private set; }

        public AlertDefinitionStatus Status { get; private set; }

        public IReadOnlyCollection<WorkflowStep> WorkflowSteps
            => _workflowSteps;

        public IReadOnlyCollection<AlertDefinitionAction> Actions
            => _actions;
    }
}

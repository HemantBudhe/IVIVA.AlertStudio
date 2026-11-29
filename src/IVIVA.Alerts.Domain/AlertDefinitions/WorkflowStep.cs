using IVIVA.Alerts.Domain.Common;
using IVIVA.Alerts.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.AlertDefinitions
{
    public class WorkflowStep : Entity
    {
        public int StepNo { get; private set; }

        public int StepGroupNo { get; private set; }

        public RecipientType RecipientType { get; private set; }

        public string RecipientCode { get; private set; } = null!;

        public EscalationMode EscalationMode { get; private set; }

        public int TimeoutMinutes { get; private set; }
    }
}

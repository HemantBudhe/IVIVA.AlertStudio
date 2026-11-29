using IVIVA.Alerts.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.AlertInstances
{
    public class AlertHistory : Entity
    {
        public string EventType { get; private set; } = null!;

        public long? PerformedByUserId { get; private set; }

        public DateTime OccurredOnUtc { get; private set; }
    }
}

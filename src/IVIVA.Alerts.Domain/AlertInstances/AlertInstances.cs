using IVIVA.Alerts.Domain.Common;
using IVIVA.Alerts.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.AlertInstances
{
    public class AlertInstance : AggregateRoot
    {
        private readonly List<AlertRecipient> _recipients = [];

        public string AlertCode { get; private set; } = null!;

        public AlertStatus Status { get; private set; }

        public long? OwnerUserId { get; private set; }

        public int CurrentStepNo { get; private set; }

        public int CurrentGroupNo { get; private set; }

        public IReadOnlyCollection<AlertRecipient> Recipients
            => _recipients;
    }
}

using IVIVA.Alerts.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.AlertInstances
{
    public class AlertRecipient : Entity
    {
        public long UserId { get; private set; }

        public bool IsOwner { get; private set; }
    }
}

using IVIVA.Alerts.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.AlertDefinitions
{
    public class AlertDefinitionAction : Entity
    {
        public long ActionId { get; private set; }

        public int DisplayOrder { get; private set; }
    }
}

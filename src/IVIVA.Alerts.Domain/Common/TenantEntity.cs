using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.Common
{
    public abstract class TenantEntity : Entity
    {
        public long TenantId { get; protected set; }
    }
}

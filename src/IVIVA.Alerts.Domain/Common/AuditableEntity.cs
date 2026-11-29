using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.Common
{
    public abstract class AuditableEntity : TenantEntity
    {
        public DateTime CreatedOnUtc { get; protected set; }

        public long CreatedBy { get; protected set; }

        public DateTime? ModifiedOnUtc { get; protected set; }

        public long? ModifiedBy { get; protected set; }
    }
}

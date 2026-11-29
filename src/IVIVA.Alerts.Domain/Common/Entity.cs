using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.Common
{
    public abstract class Entity
    {
        public long Id { get; protected set; }
    }
}

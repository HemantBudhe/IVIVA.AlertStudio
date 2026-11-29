using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.Common
{
    public abstract record DomainEvent(
    DateTime OccurredOnUtc);
}

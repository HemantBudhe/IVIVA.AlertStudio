using IVIVA.Alerts.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.Events
{
    public sealed record AlertClosedEvent(DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);
}

using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Domain.Common
{
    public abstract class AggregateRoot : AuditableEntity
    {
        private readonly List<DomainEvent> _domainEvents = [];

        public IReadOnlyCollection<DomainEvent> DomainEvents
            => _domainEvents.AsReadOnly();

        protected void RaiseDomainEvent(DomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}

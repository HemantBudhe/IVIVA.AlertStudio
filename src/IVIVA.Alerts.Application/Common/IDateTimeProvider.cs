using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Application.Common
{
    public interface IDateTimeProvider
    {
        DateTime UtcNow { get; }

    }
}

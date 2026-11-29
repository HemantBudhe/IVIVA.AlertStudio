using System;
using System.Collections.Generic;
using System.Text;

namespace IVIVA.Alerts.Application.Common
{
    public interface IUserContext
    {
        long UserId { get; }

        long TenantId { get; }

        string UserName { get; }
    }
}

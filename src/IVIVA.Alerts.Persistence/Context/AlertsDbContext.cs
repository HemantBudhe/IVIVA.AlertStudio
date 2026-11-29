using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace IVIVA.Alerts.Persistence.Context
{
    public sealed class AlertsDbContext : DbContext
    {
        public AlertsDbContext(
       DbContextOptions<AlertsDbContext> options)
       : base(options)
        {
        }
    }
}

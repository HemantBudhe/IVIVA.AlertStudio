
using Microsoft.Extensions.DependencyInjection;

namespace IVIVA.Alerts.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        // Notification providers and external services
        // will be registered here later.

        return services;
    }
}

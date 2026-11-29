
using Microsoft.Extensions.DependencyInjection;

namespace IVIVA.Alerts.API;

public static class DependencyInjection
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services)
    {
        // API-specific services will be registered here.

        return services;
    }
}

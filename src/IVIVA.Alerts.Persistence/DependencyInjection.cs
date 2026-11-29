
using Microsoft.Extensions.DependencyInjection;

namespace IVIVA.Alerts.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services)
    {
        // DbContext and repository registrations
        // will be added in upcoming sprints.

        return services;
    }
}

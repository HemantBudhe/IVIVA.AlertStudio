
using IVIVA.Alerts.Domain.Interfaces;
using IVIVA.Alerts.Persistence.Context;
using IVIVA.Alerts.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IVIVA.Alerts.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AlertsDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("AlertsDb"));
        });

        services.AddScoped<
            IAlertDefinitionRepository,
            AlertDefinitionRepository>();

        services.AddScoped<
            IAlertInstanceRepository,
            AlertInstanceRepository>();

        return services;
    }
}
using EnterpriseIntegration.Application.IntegrationJobs;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseIntegration.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateIntegrationJobRequestValidator>();
        services.AddScoped<IIntegrationJobService, IntegrationJobService>();

        return services;
    }
}

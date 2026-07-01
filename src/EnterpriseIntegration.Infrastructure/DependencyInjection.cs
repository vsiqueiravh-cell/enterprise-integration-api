using EnterpriseIntegration.Application.Abstractions;
using EnterpriseIntegration.Infrastructure.Authentication;
using EnterpriseIntegration.Infrastructure.Caching;
using EnterpriseIntegration.Infrastructure.Messaging;
using EnterpriseIntegration.Infrastructure.Persistence;
using EnterpriseIntegration.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseIntegration.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var postgresConnectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres is required.");

        services.AddDbContext<IntegrationDbContext>(options =>
            options.UseNpgsql(postgresConnectionString));

        services.AddScoped<IIntegrationJobRepository, EfIntegrationJobRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<IntegrationDbContext>());

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IIntegrationEventPublisher, RabbitMqIntegrationEventPublisher>();
        services.AddSingleton<IIntegrationCache, DistributedIntegrationCache>();
        services.AddSingleton<IAccessTokenService, JwtAccessTokenService>();

        services.Configure<DemoUserOptions>(configuration.GetSection(DemoUserOptions.SectionName));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));

        var redisConnectionString = configuration.GetConnectionString("Redis");
        if (string.IsNullOrWhiteSpace(redisConnectionString))
        {
            services.AddDistributedMemoryCache();
        }
        else
        {
            services.AddStackExchangeRedisCache(options =>
                options.Configuration = redisConnectionString);
        }

        return services;
    }
}

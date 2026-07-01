namespace EnterpriseIntegration.Infrastructure.Messaging;

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public string HostName { get; init; } = "localhost";
    public int Port { get; init; } = 5672;
    public string UserName { get; init; } = "guest";
    public string Password { get; init; } = "guest";
    public string VirtualHost { get; init; } = "/";
    public string ExchangeName { get; init; } = "enterprise.integration.events";
    public string QueueName { get; init; } = "enterprise.integration.jobs";
    public string RoutingKey { get; init; } = "integration.job.dispatched";
}

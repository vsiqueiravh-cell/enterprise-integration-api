using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using EnterpriseIntegration.Application.Abstractions;
using EnterpriseIntegration.Application.IntegrationJobs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace EnterpriseIntegration.Infrastructure.Messaging;

public sealed class RabbitMqIntegrationEventPublisher : IIntegrationEventPublisher
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly ILogger<RabbitMqIntegrationEventPublisher> _logger;
    private readonly RabbitMqOptions _options;

    public RabbitMqIntegrationEventPublisher(
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqIntegrationEventPublisher> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task PublishAsync(IntegrationJobDispatchedEvent integrationEvent, CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _options.HostName,
            Port = _options.Port,
            UserName = _options.UserName,
            Password = _options.Password,
            VirtualHost = _options.VirtualHost
        };

        await using var connection = await factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync(
            _options.ExchangeName,
            ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            _options.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            _options.QueueName,
            _options.ExchangeName,
            _options.RoutingKey,
            cancellationToken: cancellationToken);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(integrationEvent, SerializerOptions));
        var properties = new BasicProperties
        {
            AppId = "enterprise-integration-api",
            ContentEncoding = Encoding.UTF8.WebName,
            ContentType = "application/json",
            CorrelationId = integrationEvent.CorrelationId,
            DeliveryMode = DeliveryModes.Persistent,
            MessageId = integrationEvent.JobId.ToString("N"),
            Timestamp = new AmqpTimestamp(integrationEvent.DispatchedAt.ToUnixTimeSeconds()),
            Type = nameof(IntegrationJobDispatchedEvent)
        };

        await channel.BasicPublishAsync(
            _options.ExchangeName,
            _options.RoutingKey,
            mandatory: true,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken);

        _logger.LogInformation(
            "Published integration job {IntegrationJobId} with correlation {CorrelationId}.",
            integrationEvent.JobId,
            integrationEvent.CorrelationId);
    }
}

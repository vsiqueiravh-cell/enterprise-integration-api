namespace EnterpriseIntegration.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}

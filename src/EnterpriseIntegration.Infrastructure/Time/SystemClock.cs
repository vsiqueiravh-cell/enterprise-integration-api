using EnterpriseIntegration.Application.Abstractions;

namespace EnterpriseIntegration.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

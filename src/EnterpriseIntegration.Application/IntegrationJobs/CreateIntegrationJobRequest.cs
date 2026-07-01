using System.Text.Json;
using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.Application.IntegrationJobs;

public sealed record CreateIntegrationJobRequest(
    EnterpriseSystem SourceSystem,
    EnterpriseSystem TargetSystem,
    IntegrationEntityType EntityType,
    JsonElement Payload,
    string RequestedBy);

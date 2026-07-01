using System.Text.Json;
using EnterpriseIntegration.Application.IntegrationJobs;
using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.UnitTests.Application;

public sealed class CreateIntegrationJobRequestValidatorTests
{
    private readonly CreateIntegrationJobRequestValidator _validator = new();

    [Fact]
    public void Validate_RejectsArrayPayload()
    {
        using var document = JsonDocument.Parse("""[]""");
        var request = new CreateIntegrationJobRequest(
            EnterpriseSystem.Dynamics365,
            EnterpriseSystem.Sap,
            IntegrationEntityType.Customer,
            document.RootElement.Clone(),
            "victor");

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateIntegrationJobRequest.Payload));
    }

    [Fact]
    public void Validate_AcceptsEnterpriseIntegrationRequest()
    {
        using var document = JsonDocument.Parse("""{"customerAccount":"C-00991"}""");
        var request = new CreateIntegrationJobRequest(
            EnterpriseSystem.Dynamics365,
            EnterpriseSystem.Crm,
            IntegrationEntityType.Customer,
            document.RootElement.Clone(),
            "victor");

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }
}

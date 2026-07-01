using System.Text.Json;
using FluentValidation;

namespace EnterpriseIntegration.Application.IntegrationJobs;

public sealed class CreateIntegrationJobRequestValidator : AbstractValidator<CreateIntegrationJobRequest>
{
    public CreateIntegrationJobRequestValidator()
    {
        RuleFor(request => request.SourceSystem)
            .IsInEnum();

        RuleFor(request => request.TargetSystem)
            .IsInEnum()
            .NotEqual(request => request.SourceSystem)
            .WithMessage("Source and target systems must be different.");

        RuleFor(request => request.EntityType)
            .IsInEnum();

        RuleFor(request => request.RequestedBy)
            .NotEmpty()
            .MaximumLength(120);

        RuleFor(request => request.Payload)
            .Must(ContainObjectPayload)
            .WithMessage("Payload must be a JSON object.");
    }

    private static bool ContainObjectPayload(JsonElement payload)
    {
        return payload.ValueKind == JsonValueKind.Object;
    }
}

using EnterpriseIntegration.Application.Abstractions;
using EnterpriseIntegration.Application.Common;
using EnterpriseIntegration.Domain.Entities;
using FluentValidation;

namespace EnterpriseIntegration.Application.IntegrationJobs;

public sealed class IntegrationJobService : IIntegrationJobService
{
    private readonly IClock _clock;
    private readonly IIntegrationCache _cache;
    private readonly IIntegrationEventPublisher _eventPublisher;
    private readonly IIntegrationJobRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateIntegrationJobRequest> _validator;

    public IntegrationJobService(
        IClock clock,
        IIntegrationCache cache,
        IIntegrationEventPublisher eventPublisher,
        IIntegrationJobRepository repository,
        IUnitOfWork unitOfWork,
        IValidator<CreateIntegrationJobRequest> validator)
    {
        _clock = clock;
        _cache = cache;
        _eventPublisher = eventPublisher;
        _repository = repository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<IntegrationJobResponse> CreateAsync(CreateIntegrationJobRequest request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var integrationJob = IntegrationJob.Create(
            request.SourceSystem,
            request.TargetSystem,
            request.EntityType,
            request.Payload.GetRawText(),
            request.RequestedBy,
            _clock.UtcNow);

        await _repository.AddAsync(integrationJob, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = IntegrationJobResponse.FromEntity(integrationJob);
        await _cache.SetJobAsync(response, cancellationToken);

        return response;
    }

    public async Task<IntegrationJobResponse> DispatchAsync(Guid id, CancellationToken cancellationToken)
    {
        var integrationJob = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Integration job '{id}' was not found.");

        var dispatchedAt = _clock.UtcNow;
        var integrationEvent = new IntegrationJobDispatchedEvent(
            integrationJob.Id,
            integrationJob.CorrelationId,
            integrationJob.SourceSystem,
            integrationJob.TargetSystem,
            integrationJob.EntityType,
            integrationJob.Payload,
            dispatchedAt);

        await _eventPublisher.PublishAsync(integrationEvent, cancellationToken);

        integrationJob.MarkDispatched(dispatchedAt);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = IntegrationJobResponse.FromEntity(integrationJob);
        await _cache.SetJobAsync(response, cancellationToken);

        return response;
    }

    public async Task<IntegrationJobResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var cached = await _cache.GetJobAsync(id, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var integrationJob = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Integration job '{id}' was not found.");

        var response = IntegrationJobResponse.FromEntity(integrationJob);
        await _cache.SetJobAsync(response, cancellationToken);

        return response;
    }

    public async Task<IReadOnlyCollection<IntegrationJobResponse>> SearchAsync(
        IntegrationJobSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        var integrationJobs = await _repository.SearchAsync(criteria, cancellationToken);
        return integrationJobs.Select(IntegrationJobResponse.FromEntity).ToArray();
    }
}

using System.Text;
using System.Text.Json.Serialization;
using EnterpriseIntegration.Api.Support;
using EnterpriseIntegration.Application;
using EnterpriseIntegration.Application.Abstractions;
using EnterpriseIntegration.Application.IntegrationJobs;
using EnterpriseIntegration.Application.Security;
using EnterpriseIntegration.Domain.Enums;
using EnterpriseIntegration.Infrastructure;
using EnterpriseIntegration.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Enterprise Integration API",
        Version = "v1",
        Description = "Reference API for enterprise integration patterns across ERP, CRM and REST systems."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", document, null),
            []
        }
    });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>() ?? new JwtOptions();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("integration:write", policy => policy.RequireRole("IntegrationAdmin"));

var app = builder.Build();

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DocumentTitle = "Enterprise Integration API";
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Enterprise Integration API v1");
});

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health").AllowAnonymous();

var api = app.MapGroup("/api/v1");

api.MapPost("/auth/token", (LoginRequest request, IAccessTokenService tokenService) =>
    Results.Ok(tokenService.CreateToken(request)))
    .AllowAnonymous()
    .WithTags("Authentication")
    .WithName("CreateAccessToken")
    .Produces<AccessTokenResponse>();

var integrationJobs = api.MapGroup("/integration-jobs")
    .RequireAuthorization()
    .WithTags("Integration Jobs");

integrationJobs.MapPost("", async (
    CreateIntegrationJobRequest request,
    IIntegrationJobService service,
    CancellationToken cancellationToken) =>
{
    var response = await service.CreateAsync(request, cancellationToken);
    return Results.Created($"/api/v1/integration-jobs/{response.Id}", response);
})
.RequireAuthorization("integration:write")
.WithName("CreateIntegrationJob")
.Produces<IntegrationJobResponse>(StatusCodes.Status201Created)
.ProducesValidationProblem();

integrationJobs.MapPost("/{id:guid}/dispatch", async (
    Guid id,
    IIntegrationJobService service,
    CancellationToken cancellationToken) =>
{
    var response = await service.DispatchAsync(id, cancellationToken);
    return Results.Ok(response);
})
.RequireAuthorization("integration:write")
.WithName("DispatchIntegrationJob")
.Produces<IntegrationJobResponse>();

integrationJobs.MapGet("/{id:guid}", async (
    Guid id,
    IIntegrationJobService service,
    CancellationToken cancellationToken) =>
{
    var response = await service.GetByIdAsync(id, cancellationToken);
    return Results.Ok(response);
})
.WithName("GetIntegrationJobById")
.Produces<IntegrationJobResponse>();

integrationJobs.MapGet("", async (
    EnterpriseSystem? sourceSystem,
    EnterpriseSystem? targetSystem,
    IntegrationEntityType? entityType,
    IntegrationJobStatus? status,
    int? page,
    int? pageSize,
    IIntegrationJobService service,
    CancellationToken cancellationToken) =>
{
    var criteria = new IntegrationJobSearchCriteria(
        sourceSystem,
        targetSystem,
        entityType,
        status,
        page ?? 1,
        pageSize ?? 25);

    var response = await service.SearchAsync(criteria, cancellationToken);
    return Results.Ok(response);
})
.WithName("SearchIntegrationJobs")
.Produces<IReadOnlyCollection<IntegrationJobResponse>>();

app.Run();

public partial class Program;

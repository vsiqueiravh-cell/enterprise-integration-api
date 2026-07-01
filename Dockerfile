FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY NuGet.Config ./
COPY EnterpriseIntegrationApi.slnx ./
COPY Directory.Build.props ./
COPY src/EnterpriseIntegration.Domain/EnterpriseIntegration.Domain.csproj src/EnterpriseIntegration.Domain/
COPY src/EnterpriseIntegration.Application/EnterpriseIntegration.Application.csproj src/EnterpriseIntegration.Application/
COPY src/EnterpriseIntegration.Infrastructure/EnterpriseIntegration.Infrastructure.csproj src/EnterpriseIntegration.Infrastructure/
COPY src/EnterpriseIntegration.Api/EnterpriseIntegration.Api.csproj src/EnterpriseIntegration.Api/
COPY tests/EnterpriseIntegration.UnitTests/EnterpriseIntegration.UnitTests.csproj tests/EnterpriseIntegration.UnitTests/

RUN dotnet restore EnterpriseIntegrationApi.slnx

COPY . .
RUN dotnet publish src/EnterpriseIntegration.Api/EnterpriseIntegration.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EnterpriseIntegration.Api.dll"]

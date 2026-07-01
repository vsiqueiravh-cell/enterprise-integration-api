# Architecture

This project models a realistic enterprise integration boundary without using confidential client code.

```mermaid
flowchart LR
    Client["API Consumer"] --> Api["ASP.NET Core API"]
    Api --> Auth["JWT Authentication"]
    Api --> App["Application Services"]
    App --> Domain["Domain Model"]
    App --> Cache["Redis Cache"]
    App --> Db["PostgreSQL"]
    App --> Bus["RabbitMQ Topic Exchange"]
    Bus --> Sap["SAP Adapter"]
    Bus --> Crm["CRM Adapter"]
    Bus --> Erp["ERP Adapter"]
    Bus --> Rest["External REST APIs"]
```

## Boundaries

- `Domain` owns business rules and state transitions.
- `Application` owns use cases, validation and integration contracts.
- `Infrastructure` owns EF Core, Redis, RabbitMQ and JWT token creation.
- `Api` owns HTTP concerns, OpenAPI documentation, authentication and error handling.

## Integration Flow

1. A client creates an integration job with a source system, target system and JSON payload.
2. The job is persisted in PostgreSQL with audit entries.
3. The API can dispatch the job to RabbitMQ using a topic exchange and routing key.
4. The job response is cached in Redis for fast read access.
5. Downstream systems are represented by fictional adapters and message consumers.

CREATE TABLE IF NOT EXISTS integration_jobs (
    "Id" uuid PRIMARY KEY,
    "CorrelationId" varchar(64) NOT NULL UNIQUE,
    "SourceSystem" varchar(40) NOT NULL,
    "TargetSystem" varchar(40) NOT NULL,
    "EntityType" varchar(40) NOT NULL,
    "Payload" jsonb NOT NULL,
    "RequestedBy" varchar(120) NOT NULL,
    "Status" varchar(32) NOT NULL,
    "CreatedAt" timestamptz NOT NULL,
    "DispatchedAt" timestamptz NULL,
    "CompletedAt" timestamptz NULL,
    "FailureReason" varchar(600) NULL
);

CREATE TABLE IF NOT EXISTS integration_audit_entries (
    "Id" uuid PRIMARY KEY,
    "IntegrationJobId" uuid NOT NULL REFERENCES integration_jobs ("Id") ON DELETE CASCADE,
    "Status" varchar(32) NOT NULL,
    "Message" varchar(600) NOT NULL,
    "CreatedAt" timestamptz NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_integration_jobs_source_target_status
    ON integration_jobs ("SourceSystem", "TargetSystem", "Status");

CREATE INDEX IF NOT EXISTS ix_integration_audit_entries_integration_job_id
    ON integration_audit_entries ("IntegrationJobId");

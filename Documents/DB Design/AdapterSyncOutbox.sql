-- 主库 MES：出站同步跟踪表

CREATE TABLE IF NOT EXISTS "AdapterSyncOutbox" (
    "Id" SERIAL PRIMARY KEY,
    "SourceType" VARCHAR(50) NOT NULL,
    "SourceId" INT NOT NULL,
    "AdapterTable" VARCHAR(50) NOT NULL,
    "AdapterRowId" INT NOT NULL,
    "SyncStatus" INT NOT NULL,
    "RetryCount" INT NOT NULL DEFAULT 0,
    "LastError" VARCHAR(500),
    "NextRetryAt" TIMESTAMP,
    "CreatedAt" TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP NOT NULL
);

CREATE INDEX IF NOT EXISTS "IX_AdapterSyncOutbox_Source" ON "AdapterSyncOutbox" ("SourceType", "SourceId");
CREATE INDEX IF NOT EXISTS "IX_AdapterSyncOutbox_Status" ON "AdapterSyncOutbox" ("SyncStatus");

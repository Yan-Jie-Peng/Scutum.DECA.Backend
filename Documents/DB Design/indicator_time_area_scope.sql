-- Indicator 时间维度与适用 Area 配置
-- 空关联 = 该指标不参与 Cube 聚合；本脚本为已有指标种子全量时间维 + 全 Area，保持与现网一致。

CREATE SEQUENCE IF NOT EXISTS "IndicatorTimeGranularity_Id_seq";

CREATE TABLE IF NOT EXISTS "IndicatorTimeGranularity" (
    "Id" integer NOT NULL DEFAULT nextval('"IndicatorTimeGranularity_Id_seq"'::regclass),
    "IndicatorId" integer NOT NULL,
    "TimeGranularity" integer NOT NULL,
    CONSTRAINT "PK_INDICATORTIMEGRAN" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_INDTIMEGRAN_REF_IND" FOREIGN KEY ("IndicatorId")
        REFERENCES "Indicator" ("IndicatorId") ON DELETE CASCADE
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_INDTIMEGRAN_IND_TG"
    ON "IndicatorTimeGranularity" ("IndicatorId", "TimeGranularity");

CREATE INDEX IF NOT EXISTS "IX_INDTIMEGRAN_IND"
    ON "IndicatorTimeGranularity" ("IndicatorId");

COMMENT ON TABLE "IndicatorTimeGranularity" IS '指标启用的时间粒度';
COMMENT ON COLUMN "IndicatorTimeGranularity"."TimeGranularity" IS '时间粒度：YEAR=10 / MONTH=20 / WEEK=30 / DAY=40 / WORKSHIFT=50';

CREATE SEQUENCE IF NOT EXISTS "IndicatorArea_Id_seq";

CREATE TABLE IF NOT EXISTS "IndicatorArea" (
    "Id" integer NOT NULL DEFAULT nextval('"IndicatorArea_Id_seq"'::regclass),
    "IndicatorId" integer NOT NULL,
    "AreaId" integer NOT NULL,
    CONSTRAINT "PK_INDICATORAREA" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_INDAREA_REF_IND" FOREIGN KEY ("IndicatorId")
        REFERENCES "Indicator" ("IndicatorId") ON DELETE CASCADE,
    CONSTRAINT "FK_INDAREA_REF_AREA" FOREIGN KEY ("AreaId")
        REFERENCES "Area" ("AreaId") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_INDAREA_IND_AREA"
    ON "IndicatorArea" ("IndicatorId", "AreaId");

CREATE INDEX IF NOT EXISTS "IX_INDAREA_IND"
    ON "IndicatorArea" ("IndicatorId");

CREATE INDEX IF NOT EXISTS "IX_INDAREA_AREA"
    ON "IndicatorArea" ("AreaId");

COMMENT ON TABLE "IndicatorArea" IS '指标适用区域';

-- 已有指标：全开时间维（幂等）
INSERT INTO "IndicatorTimeGranularity" ("IndicatorId", "TimeGranularity")
SELECT i."IndicatorId", g."TimeGranularity"
FROM "Indicator" i
CROSS JOIN (VALUES (10), (20), (30), (40), (50)) AS g("TimeGranularity")
WHERE NOT EXISTS (
    SELECT 1 FROM "IndicatorTimeGranularity" t
    WHERE t."IndicatorId" = i."IndicatorId" AND t."TimeGranularity" = g."TimeGranularity"
);

-- 已有指标：适用全部 Area（幂等）
INSERT INTO "IndicatorArea" ("IndicatorId", "AreaId")
SELECT i."IndicatorId", a."AreaId"
FROM "Indicator" i
CROSS JOIN "Area" a
WHERE NOT EXISTS (
    SELECT 1 FROM "IndicatorArea" x
    WHERE x."IndicatorId" = i."IndicatorId" AND x."AreaId" = a."AreaId"
);

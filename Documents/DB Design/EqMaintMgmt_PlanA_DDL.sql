-- 方案A：状态字段统一为 int；EqMaintOrder 补 EqId / EqMaintSpecId

-- 1. 状态列 string -> int（空表或数值字符串可安全转换）
ALTER TABLE "EqInspSpec"
    ALTER COLUMN "EqInspSpecStatus" TYPE integer
    USING CASE
        WHEN "EqInspSpecStatus" ~ '^\d+$' THEN "EqInspSpecStatus"::integer
        ELSE 100
    END;

ALTER TABLE "EqInspOrder"
    ALTER COLUMN "EqInspOrderStatus" TYPE integer
    USING CASE
        WHEN "EqInspOrderStatus" ~ '^\d+$' THEN "EqInspOrderStatus"::integer
        ELSE 100
    END;

ALTER TABLE "EqMaintOrder"
    ALTER COLUMN "EqMaintOrderStatus" TYPE integer
    USING CASE
        WHEN "EqMaintOrderStatus" ~ '^\d+$' THEN "EqMaintOrderStatus"::integer
        ELSE 100
    END;

ALTER TABLE "EqRepairReq"
    ALTER COLUMN "EqRepairReqStatus" TYPE integer
    USING CASE
        WHEN "EqRepairReqStatus" ~ '^\d+$' THEN "EqRepairReqStatus"::integer
        ELSE 100
    END;

-- 2. EqMaintOrder 补设备与规程外键
ALTER TABLE "EqMaintOrder" ADD COLUMN IF NOT EXISTS "EqId" integer;
ALTER TABLE "EqMaintOrder" ADD COLUMN IF NOT EXISTS "EqMaintSpecId" integer;

UPDATE "EqMaintOrder" SET "EqId" = 0 WHERE "EqId" IS NULL;
UPDATE "EqMaintOrder" SET "EqMaintSpecId" = 0 WHERE "EqMaintSpecId" IS NULL;

ALTER TABLE "EqMaintOrder" ALTER COLUMN "EqId" SET NOT NULL;
ALTER TABLE "EqMaintOrder" ALTER COLUMN "EqMaintSpecId" SET NOT NULL;

ALTER TABLE "EqMaintOrder" DROP CONSTRAINT IF EXISTS "FK_EQMO_REF_EQ";
ALTER TABLE "EqMaintOrder" ADD CONSTRAINT "FK_EQMO_REF_EQ"
    FOREIGN KEY ("EqId") REFERENCES "Eq" ("EqId") ON DELETE RESTRICT;

ALTER TABLE "EqMaintOrder" DROP CONSTRAINT IF EXISTS "FK_EQMO_REF_EQMS";
ALTER TABLE "EqMaintOrder" ADD CONSTRAINT "FK_EQMO_REF_EQMS"
    FOREIGN KEY ("EqMaintSpecId") REFERENCES "EqMaintSpec" ("EqMaintSpecId") ON DELETE RESTRICT;

CREATE INDEX IF NOT EXISTS "IX_EqMaintOrder_EqId" ON "EqMaintOrder" ("EqId");
CREATE INDEX IF NOT EXISTS "IX_EqMaintOrder_EqMaintSpecId" ON "EqMaintOrder" ("EqMaintSpecId");

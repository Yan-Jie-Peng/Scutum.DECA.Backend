-- 设备点检单、设备保养单：去掉操作人/完成时间/关闭时间，增加执行人与审核信息。
-- 状态含义改为：100 等待，200 待审核，300 已审核。已不再使用 400。

ALTER TABLE "EqInspOrder" DROP CONSTRAINT IF EXISTS "FK_EQIO_REF_OPUSER";
ALTER TABLE "EqInspOrder" DROP COLUMN IF EXISTS "OperatorId";
ALTER TABLE "EqInspOrder" DROP COLUMN IF EXISTS "CompletedAt";
ALTER TABLE "EqInspOrder" DROP COLUMN IF EXISTS "ClosedAt";

ALTER TABLE "EqInspOrder" ADD COLUMN IF NOT EXISTS "StartedBy" integer;
ALTER TABLE "EqInspOrder" ADD COLUMN IF NOT EXISTS "ReviewedAt" timestamp without time zone;
ALTER TABLE "EqInspOrder" ADD COLUMN IF NOT EXISTS "ReviewedBy" integer;

COMMENT ON COLUMN "EqInspOrder"."StartedBy" IS '点检员';
COMMENT ON COLUMN "EqInspOrder"."ReviewedAt" IS '审核时间';
COMMENT ON COLUMN "EqInspOrder"."ReviewedBy" IS '审核员';

ALTER TABLE "EqMaintOrder" DROP CONSTRAINT IF EXISTS "FK_EQMO_REF_OPUSER";
ALTER TABLE "EqMaintOrder" DROP COLUMN IF EXISTS "OperatorId";
ALTER TABLE "EqMaintOrder" DROP COLUMN IF EXISTS "CompletedAt";
ALTER TABLE "EqMaintOrder" DROP COLUMN IF EXISTS "ClosedAt";

ALTER TABLE "EqMaintOrder" ADD COLUMN IF NOT EXISTS "StartedBy" integer;
ALTER TABLE "EqMaintOrder" ADD COLUMN IF NOT EXISTS "ReviewedAt" timestamp without time zone;
ALTER TABLE "EqMaintOrder" ADD COLUMN IF NOT EXISTS "ReviewedBy" integer;

COMMENT ON COLUMN "EqMaintOrder"."StartedBy" IS '保养员';
COMMENT ON COLUMN "EqMaintOrder"."ReviewedAt" IS '审核时间';
COMMENT ON COLUMN "EqMaintOrder"."ReviewedBy" IS '审核员';

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_EQIO_REF_SUSER') THEN
        ALTER TABLE "EqInspOrder"
            ADD CONSTRAINT "FK_EQIO_REF_SUSER"
            FOREIGN KEY ("StartedBy") REFERENCES "User"("UserId")
            ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_EQIO_REF_RVUSER') THEN
        ALTER TABLE "EqInspOrder"
            ADD CONSTRAINT "FK_EQIO_REF_RVUSER"
            FOREIGN KEY ("ReviewedBy") REFERENCES "User"("UserId")
            ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_EQMO_REF_SUSER') THEN
        ALTER TABLE "EqMaintOrder"
            ADD CONSTRAINT "FK_EQMO_REF_SUSER"
            FOREIGN KEY ("StartedBy") REFERENCES "User"("UserId")
            ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_EQMO_REF_RVUSER') THEN
        ALTER TABLE "EqMaintOrder"
            ADD CONSTRAINT "FK_EQMO_REF_RVUSER"
            FOREIGN KEY ("ReviewedBy") REFERENCES "User"("UserId")
            ON DELETE RESTRICT;
    END IF;
END $$;

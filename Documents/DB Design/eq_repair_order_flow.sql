-- 设备维修单增加审核人、确认人、维修结果。
-- 状态编码：100 待审核，150 已审核，200 维修中，300 待确认，400 已完成。
-- 原 100/200/300/400 数值不变：原「建立」即待审核，原「已完成」即待确认，原「已关闭」即已完成。

ALTER TABLE "EqRepairOrder" ADD COLUMN IF NOT EXISTS "ApprovedBy" integer;
ALTER TABLE "EqRepairOrder" ADD COLUMN IF NOT EXISTS "ApprovedAt" timestamp without time zone;
ALTER TABLE "EqRepairOrder" ADD COLUMN IF NOT EXISTS "ClosedBy" integer;
ALTER TABLE "EqRepairOrder" ADD COLUMN IF NOT EXISTS "RepairResult" boolean;

COMMENT ON COLUMN "EqRepairOrder"."ApprovedBy" IS '审核人';
COMMENT ON COLUMN "EqRepairOrder"."ApprovedAt" IS '审核时间';
COMMENT ON COLUMN "EqRepairOrder"."ClosedBy" IS '确认人';
COMMENT ON COLUMN "EqRepairOrder"."ClosedAt" IS '确认时间';
COMMENT ON COLUMN "EqRepairOrder"."RepairResult" IS '维修结果：true 成功，false 失败；确认前为空';

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'FK_EQRO_REF_APUSER'
    ) THEN
        ALTER TABLE "EqRepairOrder"
            ADD CONSTRAINT "FK_EQRO_REF_APUSER"
            FOREIGN KEY ("ApprovedBy") REFERENCES "User"("UserId")
            ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'FK_EQRO_REF_CLUSER'
    ) THEN
        ALTER TABLE "EqRepairOrder"
            ADD CONSTRAINT "FK_EQRO_REF_CLUSER"
            FOREIGN KEY ("ClosedBy") REFERENCES "User"("UserId")
            ON DELETE RESTRICT;
    END IF;
END $$;

-- 设备档案 Eq 增加可空部门。

ALTER TABLE "Eq" ADD COLUMN IF NOT EXISTS "DeptId" integer;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'FK_EQ_REF_DEPT'
    ) THEN
        ALTER TABLE "Eq"
            ADD CONSTRAINT "FK_EQ_REF_DEPT"
            FOREIGN KEY ("DeptId") REFERENCES "Department"("DeptId")
            ON DELETE RESTRICT;
    END IF;
END $$;

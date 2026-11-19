-- WorkingCalendar 增加必填部门，唯一性改为 工厂 + 部门 + 日期。
-- 已有记录必须先回填 DeptId，脚本不会指定默认部门。

ALTER TABLE "WorkingCalendar" ADD COLUMN IF NOT EXISTS "DeptId" integer;

-- 示例（按实际部门替换后再执行）：
-- UPDATE "WorkingCalendar" SET "DeptId" = 1 WHERE "DeptId" IS NULL;

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM "WorkingCalendar" WHERE "DeptId" IS NULL) THEN
        RAISE EXCEPTION 'WorkingCalendar 存在未指定部门的记录，请先回填 DeptId';
    END IF;
END $$;

ALTER TABLE "WorkingCalendar" ALTER COLUMN "DeptId" SET NOT NULL;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'FK_WKCALD_REF_DEPT'
    ) THEN
        ALTER TABLE "WorkingCalendar"
            ADD CONSTRAINT "FK_WKCALD_REF_DEPT"
            FOREIGN KEY ("DeptId") REFERENCES "Department"("DeptId")
            ON DELETE RESTRICT;
    END IF;
END $$;

CREATE UNIQUE INDEX IF NOT EXISTS "UX_WKCALD_SITE_DEPT_DATE"
    ON "WorkingCalendar" ("SiteId", "DeptId", "TargetDate");

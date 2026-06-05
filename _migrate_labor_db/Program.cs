using Npgsql;

const string connStr = "Host=121.41.237.41;Port=9001;Database=Scutum2;Username=postgres;Password=FDWARE_DB 4006998382";

var statements = new[]
{
    """ALTER TABLE "LineShiftSchedule" ADD COLUMN IF NOT EXISTS "ScheduleDate" date""",
    """UPDATE "LineShiftSchedule" SET "ScheduleDate" = "CreatedAt"::date WHERE "ScheduleDate" IS NULL""",
    """ALTER TABLE "LineShiftSchedule" ALTER COLUMN "ScheduleDate" SET NOT NULL""",
    """ALTER TABLE "LineShiftSchedule" ALTER COLUMN "ScheduleDate" SET DEFAULT CURRENT_DATE""",
    """ALTER TABLE "LineStartRecord" ADD COLUMN IF NOT EXISTS "ScheduleId" integer""",
    """ALTER TABLE "LineEndRecord" ADD COLUMN IF NOT EXISTS "StartRecordId" integer""",
    """
    DO $$ BEGIN
      IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_LINESTAR_REFERENCE_SCHEDULE') THEN
        ALTER TABLE "LineStartRecord" ADD CONSTRAINT "FK_LINESTAR_REFERENCE_SCHEDULE"
          FOREIGN KEY ("ScheduleId") REFERENCES "LineShiftSchedule"("Id") ON DELETE RESTRICT;
      END IF;
    END $$
    """,
    """
    DO $$ BEGIN
      IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_LINEENDR_REFERENCE_START') THEN
        ALTER TABLE "LineEndRecord" ADD CONSTRAINT "FK_LINEENDR_REFERENCE_START"
          FOREIGN KEY ("StartRecordId") REFERENCES "LineStartRecord"("Id") ON DELETE RESTRICT;
      END IF;
    END $$
    """,
    """CREATE UNIQUE INDEX IF NOT EXISTS "IX_LSS_Area_Shift_Date" ON "LineShiftSchedule" ("AreaId", "WorkShiftId", "ScheduleDate")""",
};

await using var conn = new NpgsqlConnection(connStr);
await conn.OpenAsync();

foreach (var sql in statements)
{
    await using var cmd = new NpgsqlCommand(sql, conn);
    await cmd.ExecuteNonQueryAsync();
    Console.WriteLine("OK: " + sql.Split('\n')[0].Trim());
}

Console.WriteLine("Migration completed.");

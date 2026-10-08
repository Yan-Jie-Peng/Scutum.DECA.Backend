-- KPI 事实表扩展 / FactQuality / Indicator 种子
-- 在目标库执行后，按现有 Fact* 风格维护 EF 模型即可（勿直接跑会清空 Models 的全量 scaffold）

-- FactEq：维护计数（MTBF / MTTR）
ALTER TABLE "FactEq"
    ADD COLUMN IF NOT EXISTS "FailureCount" integer NOT NULL DEFAULT 0;
ALTER TABLE "FactEq"
    ADD COLUMN IF NOT EXISTS "RepairCount" integer NOT NULL DEFAULT 0;
COMMENT ON COLUMN "FactEq"."FailureCount" IS '班次内故障次数（EqRepairReq）';
COMMENT ON COLUMN "FactEq"."RepairCount" IS '班次内完成维修次数（EqRepairOrder.CompletedAt）';

-- FactProd：达成/准时/OPE 度量
ALTER TABLE "FactProd"
    ADD COLUMN IF NOT EXISTS "StdWorkHours" numeric(18, 6) NOT NULL DEFAULT 0;
ALTER TABLE "FactProd"
    ADD COLUMN IF NOT EXISTS "ClosedOrderCount" numeric(18, 6) NOT NULL DEFAULT 0;
ALTER TABLE "FactProd"
    ADD COLUMN IF NOT EXISTS "OrderCount" numeric(18, 6) NOT NULL DEFAULT 0;
ALTER TABLE "FactProd"
    ADD COLUMN IF NOT EXISTS "PlanWindowHours" numeric(18, 6) NOT NULL DEFAULT 0;
ALTER TABLE "FactProd"
    ADD COLUMN IF NOT EXISTS "OnTimeRunHours" numeric(18, 6) NOT NULL DEFAULT 0;
COMMENT ON COLUMN "FactProd"."StdWorkHours" IS '标准作业小时 Qty*StandardTime/3600';
COMMENT ON COLUMN "FactProd"."ClosedOrderCount" IS '班次内完工/关闭工单笔数（Completed+Closed；Cube上卷按工单去重）';
COMMENT ON COLUMN "FactProd"."OrderCount" IS '班次内有过运行的工单笔数（OpRcd运行区间∩班次；无OpRcd不计；Cube上卷按工单去重）';
COMMENT ON COLUMN "FactProd"."PlanWindowHours" IS '计划期间与班次窗交集工时';
COMMENT ON COLUMN "FactProd"."OnTimeRunHours" IS '计划期间内实际工时（OpRcd∩计划窗∩班次窗）';

CREATE SEQUENCE IF NOT EXISTS "FactQuality_Id_seq";

CREATE TABLE IF NOT EXISTS "FactQuality" (
    "Id" integer NOT NULL DEFAULT nextval('"FactQuality_Id_seq"'::regclass),
    "StatsDate" integer NOT NULL,
    "WorkShiftId" integer NOT NULL,
    "SiteId" integer NOT NULL,
    "AreaId" integer NOT NULL,
    "WorkCenterId" integer NOT NULL,
    "FaiTotalCount" numeric(18, 6) NOT NULL DEFAULT 0,
    "FaiQualifiedCount" numeric(18, 6) NOT NULL DEFAULT 0,
    "ProcessTotalCount" numeric(18, 6) NOT NULL DEFAULT 0,
    "ProcessQualifiedCount" numeric(18, 6) NOT NULL DEFAULT 0,
    "FinalTotalQty" numeric(18, 6) NOT NULL DEFAULT 0,
    "FinalQualifiedQty" numeric(18, 6) NOT NULL DEFAULT 0,
    "FinalDefectQty" numeric(18, 6) NOT NULL DEFAULT 0,
    CONSTRAINT "PK_FACTQUALITY" PRIMARY KEY ("Id")
);

COMMENT ON TABLE "FactQuality" IS '质量事实表';
COMMENT ON COLUMN "FactQuality"."StatsDate" IS '统计日期';
COMMENT ON COLUMN "FactQuality"."WorkShiftId" IS '班次';
COMMENT ON COLUMN "FactQuality"."SiteId" IS '工厂';
COMMENT ON COLUMN "FactQuality"."AreaId" IS '车间';
COMMENT ON COLUMN "FactQuality"."WorkCenterId" IS '工作中心';
COMMENT ON COLUMN "FactQuality"."FaiTotalCount" IS '首件检总笔数（InspOrder/InspType=1000，已判定或已审核）';
COMMENT ON COLUMN "FactQuality"."FaiQualifiedCount" IS '首件检合格笔数（InspResult=1）';
COMMENT ON COLUMN "FactQuality"."ProcessTotalCount" IS '巡检总笔数（InspOrder/InspType=1100，已判定或已审核）';
COMMENT ON COLUMN "FactQuality"."ProcessQualifiedCount" IS '巡检合格笔数（InspResult=1）';
COMMENT ON COLUMN "FactQuality"."FinalTotalQty" IS '终检总数量（FQC/全检 InspOrder.Qty）';
COMMENT ON COLUMN "FactQuality"."FinalQualifiedQty" IS '终检合格数量（FQC/全检 InspOrder.QualifiedQty）';
COMMENT ON COLUMN "FactQuality"."FinalDefectQty" IS '终检缺陷数量（FQC/全检 InspOrderDefectDetail.Quantity 合计）';

CREATE INDEX IF NOT EXISTS "IX_FactQuality_SpaceGran" ON "FactQuality" ("SiteId", "AreaId", "WorkCenterId");
CREATE INDEX IF NOT EXISTS "IX_FactQuality_TimeGran" ON "FactQuality" ("StatsDate", "WorkShiftId");

-- 9 项 KPI + DataViz 已消费的 AvailabilityRate / PerformanceRate
INSERT INTO "Indicator" ("IndicatorType", "IndicatorCode", "IndicatorName", "IsKpi", "Memo")
SELECT v."IndicatorType", v."IndicatorCode", v."IndicatorName", v."IsKpi", v."Memo"
FROM (VALUES
    (3000, 'ProdAchvRate', '生产达成率', TRUE, '本月实际结案笔数/本月工单笔数'),
    (3000, 'ProdOnTimeRate', '生产准时率', TRUE, '计划期间内实际工时/计划期间内总工时'),
    (3000, 'Ope', '生产综合效率', TRUE, '标准作业时间/总投入时间'),
    (3000, 'Pph', '每小时产出件数', TRUE, '产线产品总数/工作小时'),
    (3000, 'Fapr', '首件合格率', TRUE, '首件检合格笔数/首件检总笔数'),
    (3000, 'Ppr', '巡检合格率', TRUE, '巡检合格笔数/巡检总笔数'),
    (2000, 'AvailabilityRate', '时间开动率', FALSE, '(TotalHours-UnscheduledDowntimeHours)/TotalHours'),
    (2000, 'PerformanceRate', '性能开动率', FALSE, 'StdWorkHours/RunHours'),
    (2000, 'Oee', '稼动率', TRUE, '时间开动率*性能开动率*合格品率'),
    (2000, 'Mtbf', '平均故障间隔时间', TRUE, '总运行时间/故障次数'),
    (2000, 'Mttr', '平均修复时间', TRUE, '总停机时间/维修次数')
) AS v("IndicatorType", "IndicatorCode", "IndicatorName", "IsKpi", "Memo")
WHERE NOT EXISTS (
    SELECT 1 FROM "Indicator" i WHERE i."IndicatorCode" = v."IndicatorCode"
);

INSERT INTO "IndicatorDef" (
    "IndicatorId", "IndicatorExpr", "IndicatorCaliber", "EffectiveFrom", "EffectiveTo",
    "IndicatorVersion", "TargetValue", "WarringValue", "CriticalValue", "NormalizeRule",
    "CreatedAt", "CreatedBy")
SELECT i."IndicatorId", d."IndicatorExpr", d."IndicatorCaliber",
       TIMESTAMP '2000-01-01 00:00:00', TIMESTAMP '9999-12-31 23:59:59',
       'v1', 0, 0, 0, '', NOW(), COALESCE((SELECT MIN("UserId") FROM "User"), 0)
FROM "Indicator" i
JOIN (VALUES
    ('ProdAchvRate', 'FactProd.ClosedOrderCount / FactProd.OrderCount * 100', 'ClosedOrderCount/OrderCount*100'),
    ('ProdOnTimeRate', 'FactProd.OnTimeRunHours / FactProd.PlanWindowHours * 100', 'OnTimeRunHours/PlanWindowHours*100'),
    ('Ope', 'FactProd.StdWorkHours / FactProd.RunHours * 100', 'StdWorkHours/RunHours*100'),
    ('Pph', 'FactProd.QualifiedQty / FactProd.RunHours', 'QualifiedQty/RunHours'),
    ('Fapr', 'FactQuality.FaiQualifiedCount / FactQuality.FaiTotalCount * 100', 'FaiQualifiedCount/FaiTotalCount*100'),
    ('Ppr', 'FactQuality.ProcessQualifiedCount / FactQuality.ProcessTotalCount * 100', 'ProcessQualifiedCount/ProcessTotalCount*100'),
    ('AvailabilityRate', '(FactEq.TotalHours - FactEq.UnscheduledDowntimeHours - FactEq.NonScheduledTimeHours) / FactEq.TotalHours * 100', '(TotalHours-Unscheduled-NonScheduled)/TotalHours*100'),
    ('PerformanceRate', 'FactProd.StdWorkHours / FactProd.RunHours * 100', 'StdWorkHours/RunHours*100'),
    ('Oee', '(FactEq.TotalHours - FactEq.UnscheduledDowntimeHours - FactEq.NonScheduledTimeHours) / FactEq.TotalHours * FactProd.StdWorkHours / FactProd.RunHours * FactProd.QualifiedQty / (FactProd.QualifiedQty + FactProd.UnqualifiedQty) * 100', 'A*P*Q*100'),
    ('Mtbf', 'FactEq.ProductiveHours / FactEq.FailureCount', 'ProductiveHours/FailureCount'),
    ('Mttr', 'FactEq.UnscheduledDowntimeHours / FactEq.FailureCount', 'UnscheduledDowntimeHours/FailureCount')
) AS d("IndicatorCode", "IndicatorExpr", "IndicatorCaliber")
    ON i."IndicatorCode" = d."IndicatorCode"
WHERE NOT EXISTS (
    SELECT 1 FROM "IndicatorDef" def
    WHERE def."IndicatorId" = i."IndicatorId" AND def."IndicatorVersion" = 'v1'
);

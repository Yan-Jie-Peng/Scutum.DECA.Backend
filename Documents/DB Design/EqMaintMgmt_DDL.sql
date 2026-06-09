-- 设备维护管理模块 DDL (点检/保养/维修)
-- PostgreSQL, PascalCase 标识符（与现有 Scutum2 库一致）

CREATE SEQUENCE IF NOT EXISTS "EqFailure_EqFailureId_seq";
CREATE SEQUENCE IF NOT EXISTS "EqInspSpec_EqInspSpecId_seq";
CREATE SEQUENCE IF NOT EXISTS "EqInspSpecItem_EqInspSpecItemId_seq";
CREATE SEQUENCE IF NOT EXISTS "EqMaintSpec_EqMaintSpecId_seq";
CREATE SEQUENCE IF NOT EXISTS "EqMaintSpecItem_EqMaintSpecItemId_seq";
CREATE SEQUENCE IF NOT EXISTS "EqInspOrder_EqInspOrderId_seq";
CREATE SEQUENCE IF NOT EXISTS "EqInspOrderDetail_EqInspOrderDetailId_seq";
CREATE SEQUENCE IF NOT EXISTS "EqMaintOrder_EqMaintOrderId_seq";
CREATE SEQUENCE IF NOT EXISTS "EqMaintOrderDetail_EqMaintOrderDetailId_seq";
CREATE SEQUENCE IF NOT EXISTS "EqRepairReq_EqRepairReqId_seq";
CREATE SEQUENCE IF NOT EXISTS "EqRepairOrder_EqRepairOrderId_seq";

CREATE TABLE IF NOT EXISTS "EqFailure" (
    "EqFailureId" integer NOT NULL DEFAULT nextval('"EqFailure_EqFailureId_seq"'::regclass),
    "FailureCode" character varying(50) NOT NULL,
    "FailureName" character varying(100) NOT NULL,
    "EqClassId" integer,
    "Severity" integer NOT NULL DEFAULT 2000,
    "IsEnable" boolean NOT NULL DEFAULT true,
    "Memo" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQFAILURE" PRIMARY KEY ("EqFailureId")
);
COMMENT ON TABLE "EqFailure" IS '设备故障代码';
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EqFailure_Code" ON "EqFailure" ("FailureCode");

CREATE TABLE IF NOT EXISTS "EqInspSpec" (
    "EqInspSpecId" integer NOT NULL DEFAULT nextval('"EqInspSpec_EqInspSpecId_seq"'::regclass),
    "EqClassId" integer NOT NULL,
    "SpecCode" character varying(50) NOT NULL,
    "SpecName" character varying(100) NOT NULL,
    "SpecVersion" character varying(10) NOT NULL DEFAULT ''::character varying,
    "InspCycleType" integer NOT NULL DEFAULT 1000,
    "CycleValue" integer NOT NULL DEFAULT 1,
    "EqInspSpecStatus" integer NOT NULL DEFAULT 100,
    "DesignedAt" timestamp without time zone NOT NULL,
    "DesignedBy" integer NOT NULL,
    "ReviewedAt" timestamp without time zone,
    "ReviewedBy" integer,
    "ReleasedAt" timestamp without time zone,
    "ReleasedBy" integer,
    "ObsoletedAt" timestamp without time zone,
    "ObsoletedBy" integer,
    "Memo" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQINSPSPEC" PRIMARY KEY ("EqInspSpecId")
);
COMMENT ON TABLE "EqInspSpec" IS '设备点检规程';
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EqInspSpec_CodeVer" ON "EqInspSpec" ("SpecCode", "SpecVersion");

CREATE TABLE IF NOT EXISTS "EqInspSpecItem" (
    "EqInspSpecItemId" integer NOT NULL DEFAULT nextval('"EqInspSpecItem_EqInspSpecItemId_seq"'::regclass),
    "EqInspSpecId" integer NOT NULL,
    "InspItemType" integer NOT NULL DEFAULT 9900,
    "InspItemSn" integer NOT NULL,
    "InspItemName" character varying(100) NOT NULL,
    "ValueType" integer NOT NULL DEFAULT 3000,
    "ValuePrecision" integer NOT NULL DEFAULT 0,
    "NominalValue" character varying(50) NOT NULL DEFAULT ''::character varying,
    "LslValue" character varying(50) NOT NULL DEFAULT ''::character varying,
    "UslValue" character varying(50) NOT NULL DEFAULT ''::character varying,
    "InspMethodDesc" character varying(500) NOT NULL DEFAULT ''::character varying,
    "IsRequired" boolean NOT NULL DEFAULT true,
    "Memo" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQINSPSPECITEM" PRIMARY KEY ("EqInspSpecItemId")
);
COMMENT ON TABLE "EqInspSpecItem" IS '设备点检规程项目';

CREATE TABLE IF NOT EXISTS "EqMaintSpec" (
    "EqMaintSpecId" integer NOT NULL DEFAULT nextval('"EqMaintSpec_EqMaintSpecId_seq"'::regclass),
    "EqClassId" integer NOT NULL,
    "SpecCode" character varying(50) NOT NULL,
    "SpecName" character varying(100) NOT NULL,
    "SpecVersion" character varying(10) NOT NULL DEFAULT ''::character varying,
    "MaintCycleType" integer NOT NULL DEFAULT 1000,
    "CycleValue" integer NOT NULL DEFAULT 1,
    "EqMaintSpecStatus" integer NOT NULL DEFAULT 100,
    "DesignedAt" timestamp without time zone NOT NULL,
    "DesignedBy" integer NOT NULL,
    "ReviewedAt" timestamp without time zone,
    "ReviewedBy" integer,
    "ReleasedAt" timestamp without time zone,
    "ReleasedBy" integer,
    "ObsoletedAt" timestamp without time zone,
    "ObsoletedBy" integer,
    "Memo" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQMAINTSPEC" PRIMARY KEY ("EqMaintSpecId")
);
COMMENT ON TABLE "EqMaintSpec" IS '设备保养规程';
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EqMaintSpec_CodeVer" ON "EqMaintSpec" ("SpecCode", "SpecVersion");

CREATE TABLE IF NOT EXISTS "EqMaintSpecItem" (
    "EqMaintSpecItemId" integer NOT NULL DEFAULT nextval('"EqMaintSpecItem_EqMaintSpecItemId_seq"'::regclass),
    "EqMaintSpecId" integer NOT NULL,
    "MaintItemSn" integer NOT NULL,
    "MaintItemName" character varying(100) NOT NULL,
    "MaintStandard" character varying(500) NOT NULL DEFAULT ''::character varying,
    "EstHours" numeric(8,2) NOT NULL DEFAULT 0,
    "ToolMaterialDesc" character varying(500) NOT NULL DEFAULT ''::character varying,
    "Memo" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQMAINTSPECITEM" PRIMARY KEY ("EqMaintSpecItemId")
);
COMMENT ON TABLE "EqMaintSpecItem" IS '设备保养规程项目';

CREATE TABLE IF NOT EXISTS "EqInspOrder" (
    "EqInspOrderId" integer NOT NULL DEFAULT nextval('"EqInspOrder_EqInspOrderId_seq"'::regclass),
    "OrderNo" character varying(50) NOT NULL,
    "EqId" integer NOT NULL,
    "EqInspSpecId" integer NOT NULL,
    "PlanDate" date NOT NULL,
    "EqInspOrderStatus" integer NOT NULL DEFAULT 100,
    "ExecutorId" integer,
    "StartedAt" timestamp without time zone,
    "CompletedAt" timestamp without time zone,
    "ClosedAt" timestamp without time zone,
    "CreatedAt" timestamp without time zone NOT NULL,
    "CreatedBy" integer NOT NULL,
    "Memo" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQINSPORDER" PRIMARY KEY ("EqInspOrderId")
);
COMMENT ON TABLE "EqInspOrder" IS '设备点检单';
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EqInspOrder_No" ON "EqInspOrder" ("OrderNo");

CREATE TABLE IF NOT EXISTS "EqInspOrderDetail" (
    "EqInspOrderDetailId" integer NOT NULL DEFAULT nextval('"EqInspOrderDetail_EqInspOrderDetailId_seq"'::regclass),
    "EqInspOrderId" integer NOT NULL,
    "EqInspSpecItemId" integer NOT NULL,
    "InspItemSn" integer NOT NULL,
    "InspItemName" character varying(100) NOT NULL,
    "ItemValue" character varying(100) NOT NULL DEFAULT ''::character varying,
    "InspResult" integer NOT NULL DEFAULT 0,
    "Remark" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQINSPORDERDETAIL" PRIMARY KEY ("EqInspOrderDetailId")
);
COMMENT ON TABLE "EqInspOrderDetail" IS '设备点检单明细';

CREATE TABLE IF NOT EXISTS "EqMaintOrder" (
    "EqMaintOrderId" integer NOT NULL DEFAULT nextval('"EqMaintOrder_EqMaintOrderId_seq"'::regclass),
    "OrderNo" character varying(50) NOT NULL,
    "EqId" integer NOT NULL,
    "EqMaintSpecId" integer NOT NULL,
    "PlanDate" date NOT NULL,
    "EqMaintOrderStatus" integer NOT NULL DEFAULT 100,
    "ExecutorId" integer,
    "StartedAt" timestamp without time zone,
    "CompletedAt" timestamp without time zone,
    "ClosedAt" timestamp without time zone,
    "CreatedAt" timestamp without time zone NOT NULL,
    "CreatedBy" integer NOT NULL,
    "Memo" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQMAINTORDER" PRIMARY KEY ("EqMaintOrderId")
);
COMMENT ON TABLE "EqMaintOrder" IS '设备保养单';
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EqMaintOrder_No" ON "EqMaintOrder" ("OrderNo");

CREATE TABLE IF NOT EXISTS "EqMaintOrderDetail" (
    "EqMaintOrderDetailId" integer NOT NULL DEFAULT nextval('"EqMaintOrderDetail_EqMaintOrderDetailId_seq"'::regclass),
    "EqMaintOrderId" integer NOT NULL,
    "EqMaintSpecItemId" integer NOT NULL,
    "MaintItemSn" integer NOT NULL,
    "MaintItemName" character varying(100) NOT NULL,
    "DoneFlag" boolean NOT NULL DEFAULT false,
    "Remark" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQMAINTORDERDETAIL" PRIMARY KEY ("EqMaintOrderDetailId")
);
COMMENT ON TABLE "EqMaintOrderDetail" IS '设备保养单明细';

CREATE TABLE IF NOT EXISTS "EqRepairReq" (
    "EqRepairReqId" integer NOT NULL DEFAULT nextval('"EqRepairReq_EqRepairReqId_seq"'::regclass),
    "ReqNo" character varying(50) NOT NULL,
    "EqId" integer NOT NULL,
    "EqFailureId" integer,
    "FaultDesc" character varying(500) NOT NULL DEFAULT ''::character varying,
    "Priority" integer NOT NULL DEFAULT 2000,
    "EqRepairReqStatus" integer NOT NULL DEFAULT 100,
    "CreatedAt" timestamp without time zone NOT NULL,
    "CreatedBy" integer NOT NULL,
    "ApprovedAt" timestamp without time zone,
    "ApprovedBy" integer,
    "Memo" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQREPAIRREQ" PRIMARY KEY ("EqRepairReqId")
);
COMMENT ON TABLE "EqRepairReq" IS '设备维修申请';
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EqRepairReq_No" ON "EqRepairReq" ("ReqNo");

CREATE TABLE IF NOT EXISTS "EqRepairOrder" (
    "EqRepairOrderId" integer NOT NULL DEFAULT nextval('"EqRepairOrder_EqRepairOrderId_seq"'::regclass),
    "OrderNo" character varying(50) NOT NULL,
    "EqRepairReqId" integer NOT NULL,
    "EqId" integer NOT NULL,
    "AssignTo" integer,
    "RootCause" character varying(500) NOT NULL DEFAULT ''::character varying,
    "Solution" character varying(500) NOT NULL DEFAULT ''::character varying,
    "EqRepairOrderStatus" integer NOT NULL DEFAULT 100,
    "StartedAt" timestamp without time zone,
    "CompletedAt" timestamp without time zone,
    "ClosedAt" timestamp without time zone,
    "CreatedAt" timestamp without time zone NOT NULL,
    "CreatedBy" integer NOT NULL,
    "Memo" character varying(500) NOT NULL DEFAULT ''::character varying,
    CONSTRAINT "PK_EQREPAIRORDER" PRIMARY KEY ("EqRepairOrderId")
);
COMMENT ON TABLE "EqRepairOrder" IS '设备维修单';
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EqRepairOrder_No" ON "EqRepairOrder" ("OrderNo");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EqRepairOrder_Req" ON "EqRepairOrder" ("EqRepairReqId");

-- Foreign Keys
ALTER TABLE "EqFailure" DROP CONSTRAINT IF EXISTS "FK_EQFAILURE_REF_EQCLASS";
ALTER TABLE "EqFailure" ADD CONSTRAINT "FK_EQFAILURE_REF_EQCLASS" FOREIGN KEY ("EqClassId") REFERENCES "EqClass" ("EqClassId") ON DELETE RESTRICT;

ALTER TABLE "EqInspSpec" DROP CONSTRAINT IF EXISTS "FK_EQINSPSPEC_REF_EQCLASS";
ALTER TABLE "EqInspSpec" ADD CONSTRAINT "FK_EQINSPSPEC_REF_EQCLASS" FOREIGN KEY ("EqClassId") REFERENCES "EqClass" ("EqClassId") ON DELETE RESTRICT;
ALTER TABLE "EqInspSpec" DROP CONSTRAINT IF EXISTS "FK_EQINSPSPEC_REF_DUSER";
ALTER TABLE "EqInspSpec" ADD CONSTRAINT "FK_EQINSPSPEC_REF_DUSER" FOREIGN KEY ("DesignedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;
ALTER TABLE "EqInspSpec" DROP CONSTRAINT IF EXISTS "FK_EQINSPSPEC_REF_RVUSER";
ALTER TABLE "EqInspSpec" ADD CONSTRAINT "FK_EQINSPSPEC_REF_RVUSER" FOREIGN KEY ("ReviewedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;
ALTER TABLE "EqInspSpec" DROP CONSTRAINT IF EXISTS "FK_EQINSPSPEC_REF_RLUSER";
ALTER TABLE "EqInspSpec" ADD CONSTRAINT "FK_EQINSPSPEC_REF_RLUSER" FOREIGN KEY ("ReleasedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;
ALTER TABLE "EqInspSpec" DROP CONSTRAINT IF EXISTS "FK_EQINSPSPEC_REF_OUSER";
ALTER TABLE "EqInspSpec" ADD CONSTRAINT "FK_EQINSPSPEC_REF_OUSER" FOREIGN KEY ("ObsoletedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;

ALTER TABLE "EqInspSpecItem" DROP CONSTRAINT IF EXISTS "FK_EQINSPSPECITEM_REF_SPEC";
ALTER TABLE "EqInspSpecItem" ADD CONSTRAINT "FK_EQINSPSPECITEM_REF_SPEC" FOREIGN KEY ("EqInspSpecId") REFERENCES "EqInspSpec" ("EqInspSpecId") ON DELETE CASCADE;

ALTER TABLE "EqMaintSpec" DROP CONSTRAINT IF EXISTS "FK_EQMAINTSPEC_REF_EQCLASS";
ALTER TABLE "EqMaintSpec" ADD CONSTRAINT "FK_EQMAINTSPEC_REF_EQCLASS" FOREIGN KEY ("EqClassId") REFERENCES "EqClass" ("EqClassId") ON DELETE RESTRICT;
ALTER TABLE "EqMaintSpec" DROP CONSTRAINT IF EXISTS "FK_EQMAINTSPEC_REF_DUSER";
ALTER TABLE "EqMaintSpec" ADD CONSTRAINT "FK_EQMAINTSPEC_REF_DUSER" FOREIGN KEY ("DesignedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;
ALTER TABLE "EqMaintSpec" DROP CONSTRAINT IF EXISTS "FK_EQMAINTSPEC_REF_RVUSER";
ALTER TABLE "EqMaintSpec" ADD CONSTRAINT "FK_EQMAINTSPEC_REF_RVUSER" FOREIGN KEY ("ReviewedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;
ALTER TABLE "EqMaintSpec" DROP CONSTRAINT IF EXISTS "FK_EQMAINTSPEC_REF_RLUSER";
ALTER TABLE "EqMaintSpec" ADD CONSTRAINT "FK_EQMAINTSPEC_REF_RLUSER" FOREIGN KEY ("ReleasedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;
ALTER TABLE "EqMaintSpec" DROP CONSTRAINT IF EXISTS "FK_EQMAINTSPEC_REF_OUSER";
ALTER TABLE "EqMaintSpec" ADD CONSTRAINT "FK_EQMAINTSPEC_REF_OUSER" FOREIGN KEY ("ObsoletedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;

ALTER TABLE "EqMaintSpecItem" DROP CONSTRAINT IF EXISTS "FK_EQMAINTSPECITEM_REF_SPEC";
ALTER TABLE "EqMaintSpecItem" ADD CONSTRAINT "FK_EQMAINTSPECITEM_REF_SPEC" FOREIGN KEY ("EqMaintSpecId") REFERENCES "EqMaintSpec" ("EqMaintSpecId") ON DELETE CASCADE;

ALTER TABLE "EqInspOrder" DROP CONSTRAINT IF EXISTS "FK_EQINSPORDER_REF_EQ";
ALTER TABLE "EqInspOrder" ADD CONSTRAINT "FK_EQINSPORDER_REF_EQ" FOREIGN KEY ("EqId") REFERENCES "Eq" ("EqId") ON DELETE RESTRICT;
ALTER TABLE "EqInspOrder" DROP CONSTRAINT IF EXISTS "FK_EQINSPORDER_REF_SPEC";
ALTER TABLE "EqInspOrder" ADD CONSTRAINT "FK_EQINSPORDER_REF_SPEC" FOREIGN KEY ("EqInspSpecId") REFERENCES "EqInspSpec" ("EqInspSpecId") ON DELETE RESTRICT;
ALTER TABLE "EqInspOrder" DROP CONSTRAINT IF EXISTS "FK_EQINSPORDER_REF_CUSER";
ALTER TABLE "EqInspOrder" ADD CONSTRAINT "FK_EQINSPORDER_REF_CUSER" FOREIGN KEY ("CreatedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;
ALTER TABLE "EqInspOrder" DROP CONSTRAINT IF EXISTS "FK_EQINSPORDER_REF_EXEC";
ALTER TABLE "EqInspOrder" ADD CONSTRAINT "FK_EQINSPORDER_REF_EXEC" FOREIGN KEY ("ExecutorId") REFERENCES "User" ("UserId") ON DELETE RESTRICT;

ALTER TABLE "EqInspOrderDetail" DROP CONSTRAINT IF EXISTS "FK_EQINSPORDERDETAIL_REF_ORDER";
ALTER TABLE "EqInspOrderDetail" ADD CONSTRAINT "FK_EQINSPORDERDETAIL_REF_ORDER" FOREIGN KEY ("EqInspOrderId") REFERENCES "EqInspOrder" ("EqInspOrderId") ON DELETE CASCADE;
ALTER TABLE "EqInspOrderDetail" DROP CONSTRAINT IF EXISTS "FK_EQINSPORDERDETAIL_REF_ITEM";
ALTER TABLE "EqInspOrderDetail" ADD CONSTRAINT "FK_EQINSPORDERDETAIL_REF_ITEM" FOREIGN KEY ("EqInspSpecItemId") REFERENCES "EqInspSpecItem" ("EqInspSpecItemId") ON DELETE RESTRICT;

ALTER TABLE "EqMaintOrder" DROP CONSTRAINT IF EXISTS "FK_EQMAINTORDER_REF_EQ";
ALTER TABLE "EqMaintOrder" ADD CONSTRAINT "FK_EQMAINTORDER_REF_EQ" FOREIGN KEY ("EqId") REFERENCES "Eq" ("EqId") ON DELETE RESTRICT;
ALTER TABLE "EqMaintOrder" DROP CONSTRAINT IF EXISTS "FK_EQMAINTORDER_REF_SPEC";
ALTER TABLE "EqMaintOrder" ADD CONSTRAINT "FK_EQMAINTORDER_REF_SPEC" FOREIGN KEY ("EqMaintSpecId") REFERENCES "EqMaintSpec" ("EqMaintSpecId") ON DELETE RESTRICT;
ALTER TABLE "EqMaintOrder" DROP CONSTRAINT IF EXISTS "FK_EQMAINTORDER_REF_CUSER";
ALTER TABLE "EqMaintOrder" ADD CONSTRAINT "FK_EQMAINTORDER_REF_CUSER" FOREIGN KEY ("CreatedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;
ALTER TABLE "EqMaintOrder" DROP CONSTRAINT IF EXISTS "FK_EQMAINTORDER_REF_EXEC";
ALTER TABLE "EqMaintOrder" ADD CONSTRAINT "FK_EQMAINTORDER_REF_EXEC" FOREIGN KEY ("ExecutorId") REFERENCES "User" ("UserId") ON DELETE RESTRICT;

ALTER TABLE "EqMaintOrderDetail" DROP CONSTRAINT IF EXISTS "FK_EQMAINTORDERDETAIL_REF_ORDER";
ALTER TABLE "EqMaintOrderDetail" ADD CONSTRAINT "FK_EQMAINTORDERDETAIL_REF_ORDER" FOREIGN KEY ("EqMaintOrderId") REFERENCES "EqMaintOrder" ("EqMaintOrderId") ON DELETE CASCADE;
ALTER TABLE "EqMaintOrderDetail" DROP CONSTRAINT IF EXISTS "FK_EQMAINTORDERDETAIL_REF_ITEM";
ALTER TABLE "EqMaintOrderDetail" ADD CONSTRAINT "FK_EQMAINTORDERDETAIL_REF_ITEM" FOREIGN KEY ("EqMaintSpecItemId") REFERENCES "EqMaintSpecItem" ("EqMaintSpecItemId") ON DELETE RESTRICT;

ALTER TABLE "EqRepairReq" DROP CONSTRAINT IF EXISTS "FK_EQREPAIRREQ_REF_EQ";
ALTER TABLE "EqRepairReq" ADD CONSTRAINT "FK_EQREPAIRREQ_REF_EQ" FOREIGN KEY ("EqId") REFERENCES "Eq" ("EqId") ON DELETE RESTRICT;
ALTER TABLE "EqRepairReq" DROP CONSTRAINT IF EXISTS "FK_EQREPAIRREQ_REF_FAILURE";
ALTER TABLE "EqRepairReq" ADD CONSTRAINT "FK_EQREPAIRREQ_REF_FAILURE" FOREIGN KEY ("EqFailureId") REFERENCES "EqFailure" ("EqFailureId") ON DELETE RESTRICT;
ALTER TABLE "EqRepairReq" DROP CONSTRAINT IF EXISTS "FK_EQREPAIRREQ_REF_CUSER";
ALTER TABLE "EqRepairReq" ADD CONSTRAINT "FK_EQREPAIRREQ_REF_CUSER" FOREIGN KEY ("CreatedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;
ALTER TABLE "EqRepairReq" DROP CONSTRAINT IF EXISTS "FK_EQREPAIRREQ_REF_AUSER";
ALTER TABLE "EqRepairReq" ADD CONSTRAINT "FK_EQREPAIRREQ_REF_AUSER" FOREIGN KEY ("ApprovedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;

ALTER TABLE "EqRepairOrder" DROP CONSTRAINT IF EXISTS "FK_EQREPAIRORDER_REF_REQ";
ALTER TABLE "EqRepairOrder" ADD CONSTRAINT "FK_EQREPAIRORDER_REF_REQ" FOREIGN KEY ("EqRepairReqId") REFERENCES "EqRepairReq" ("EqRepairReqId") ON DELETE RESTRICT;
ALTER TABLE "EqRepairOrder" DROP CONSTRAINT IF EXISTS "FK_EQREPAIRORDER_REF_EQ";
ALTER TABLE "EqRepairOrder" ADD CONSTRAINT "FK_EQREPAIRORDER_REF_EQ" FOREIGN KEY ("EqId") REFERENCES "Eq" ("EqId") ON DELETE RESTRICT;
ALTER TABLE "EqRepairOrder" DROP CONSTRAINT IF EXISTS "FK_EQREPAIRORDER_REF_ASSIGN";
ALTER TABLE "EqRepairOrder" ADD CONSTRAINT "FK_EQREPAIRORDER_REF_ASSIGN" FOREIGN KEY ("AssignTo") REFERENCES "User" ("UserId") ON DELETE RESTRICT;
ALTER TABLE "EqRepairOrder" DROP CONSTRAINT IF EXISTS "FK_EQREPAIRORDER_REF_CUSER";
ALTER TABLE "EqRepairOrder" ADD CONSTRAINT "FK_EQREPAIRORDER_REF_CUSER" FOREIGN KEY ("CreatedBy") REFERENCES "User" ("UserId") ON DELETE RESTRICT;

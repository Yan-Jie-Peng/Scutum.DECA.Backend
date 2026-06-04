# DECA MES 系统数据库设计说明书

> 基于 Requirements.md 提取的 74 个业务实体 + 后端现有 ~200 个 Model 综合整理
> 版本: v1.0 | 日期: 2026-06-03 | 数据库: PostgreSQL + TimescaleDB

---

## 目录

1. [设计总览](#1-设计总览)
2. [核心实体-关系总图](#2-核心实体-关系总图)
3. [模块详表设计](#3-模块详表设计)
   - 3.1 主数据管理
   - 3.2 计划管理
   - 3.3 生产管理
   - 3.4 工具/模具管理
   - 3.5 质量管理
   - 3.6 设备管理
   - 3.7 安灯管理
   - 3.8 系统管理
   - 3.9 IoT 数据采集
   - 3.10 系统集成
4. [现有模型覆盖度分析](#4-现有模型覆盖度分析)
5. [缺失表清单及建表优先级](#5-缺失表清单及建表优先级)
6. [核心索引策略](#6-核心索引策略)
7. [附录: 命名规范](#7-附录-命名规范)

---

## 1. 设计总览

### 数据库选型

| 数据类别 | 存储引擎 | 说明 |
|---------|---------|------|
| 业务数据（主数据/订单/质量等） | PostgreSQL | 关系型存储，ACID 事务 |
| 实时采集数据（IoT Tag 值） | TimescaleDB | 时序数据，高效压缩和聚合查询 |
| 报警历史记录 | TimescaleDB | 时序化存储，便于趋势分析 |
| 文件/附件 | 文件系统 | 上传至服务器目录，DB 存路径 |

### 实体关系层级

```
Enterprise (企业)
 └── Site (工厂) ───────────────────────────── 1:N ── Plant (车间)
       └── Area (区域) ─────────────────────── 1:N ── WorkCenter (产线/生产中心)
             └── WorkUnit (工站) ────────────── N:M ── Eq (设备)
                   └── StorageZone (存储区/线边库) ── 1:N ── StorageUnit (存储单元)

Inventory (存货档案) ── 关联 ── Bom (BOM) ── 分离 ── Routing (工艺路线)
                                                                  └── WorkInstruction (SOP)
WorkShift (班次) ── Team (班组) ── Employee (人员)
Customer (客户) ── Supplier (供应商)

MfgOrder (制造订单) ── 1:N ── WorkOrder (生产工单) ── 1:N ── WorkCpltOrder (报工单)
                                                                      └── MaterialConsumption (扣料记录)

ControlPlan (控制计划) ── 1:N ── Sip (检验规程) ── 1:N ── InspOrder (检验单)
Tooling (工具/模具) ── ToolingSetupRecord (上下机记录)
Eq (设备) ── MaintenancePlan (保养计划) ── MaintenanceOrder (保养工单)
          ── RepairTask (维修任务) ── RepairRecord (维修记录)
AndonTask (安灯任务) ── 关联工站/设备
```

---

## 2. 核心实体-关系总图

下面用文本 ER 图展示跨模块的核心关联：

```
                        ┌─────────────────────────────┐
                        │       Enterprise            │
                        │         企业                 │
                        └──────────┬──────────────────┘
                                   │ 1:N
                        ┌──────────▼──────────────────┐
                        │        Site                 │
                        │       工厂                   │
                        └──────────┬──────────────────┘
                                   │ 1:N
                        ┌──────────▼──────────────────┐
                        │        Area                 │
                        │       车间/区域              │
                        └──────────┬──────────────────┘
                                   │ 1:N
                        ┌──────────▼──────────────────┐
                        │     WorkCenter              │
                        │     产线/生产中心            │
                        └──────┬──────────┬───────────┘
                               │ 1:N      │ 1:N
                    ┌──────────▼──┐   ┌───▼────────────┐
                    │  WorkUnit   │   │  StorageZone   │
                    │   工站      │   │   存储区       │
                    └──────┬─────┘   └───────┬────────┘
                           │ N:M             │ 1:N
                    ┌──────▼─────┐   ┌───────▼────────┐
                    │    Eq      │   │  StorageUnit   │
                    │   设备     │   │   存储单元     │
                    └────────────┘   └────────────────┘

    ┌──────────┐    ┌──────────┐    ┌───────────┐    ┌─────────────────┐
    │Inventory │◄───│   Bom    │◄───│  Routing  │◄───│  WorkInstruction│
    │ 存货档案 │    │   BOM    │    │ 工艺路线  │    │   SOP/作业指导  │
    └──────────┘    └──────────┘    └─────┬─────┘    └─────────────────┘
                                          │
                              ┌───────────┴───────────┐
                              │                       │
                    ┌─────────▼─────┐      ┌──────────▼────────┐
                    │ WorkOrder     │      │  MfgOrder         │
                    │  生产工单     │      │  制造订单(MO)     │
                    └───────┬───────┘      └───────────────────┘
                            │ 1:N
              ┌─────────────┼─────────────┐
              │             │             │
     ┌────────▼───┐  ┌─────▼─────┐  ┌───▼───────────┐
     │WorkCpltOrder│  │ Material  │  │ MaterialReturn│
     │  报工单     │  │Consumption│  │  退料记录     │
     └─────────────┘  │  扣料记录  │  └───────────────┘
                      └───────────┘

    ┌──────────┐    ┌──────────┐    ┌───────────┐    ┌───────────────┐
    │ControlPlan│──►│   Sip    │──►│ InspOrder │──►│ QualityDefect │
    │ 控制计划  │    │检验规程  │    │  检验单   │    │  质量异常     │
    └──────────┘    └──────────┘    └─────┬─────┘    └───────────────┘
                                          │
                               ┌──────────▼─────────┐
                               │    SPCData         │
                               │  SPC分析数据        │
                               └────────────────────┘

    ┌──────────┐    ┌──────────────┐    ┌──────────────────┐
    │Tooling   │───►│ToolingSetup  │◄───│  WorkOrder       │
    │工具档案  │    │Record 上下机 │    │  生产工单        │
    └────┬─────┘    └──────────────┘    └──────────────────┘
         │
    ┌────▼─────┐    ┌──────────────────┐
    │Tooling   │    │ToolingStockRecord│
    │StorageZone│   │  出入库台账      │
    └──────────┘    └──────────────────┘

    ┌──────────┐    ┌──────────────┐    ┌─────────────────┐
    │   Eq     │───►│MaintenancePlan│──►│MaintenanceOrder │
    │  设备    │    │  保养计划     │    │   保养工单      │
    └────┬─────┘    └──────────────┘    └────────┬────────┘
         │                                       │
         │                               ┌───────▼────────┐
         │                               │ Maintenance    │
         │                               │ Record         │
         │                               │ 保养记录       │
         │                               └────────────────┘
         │
    ┌────▼─────┐    ┌──────────────┐    ┌────────────────┐
    │  Eq      │───►│  RepairTask  │───►│  RepairRecord  │
    │  设备    │    │  维修任务    │    │  维修记录      │
    └──────────┘    └──────┬───────┘    └───────┬────────┘
                           │                    │
                           │             ┌──────▼────────┐
                           │             │RepairConfirm  │
                           │             │ 维修确认      │
                           │             └───────────────┘
                    ┌──────┴───────┐
                    │  AndonTask   │
                    │  安灯任务    │
                    └──────────────┘

    ┌──────────┐    ┌──────────────┐    ┌────────────────┐
    │   User   │───►│   UserRole   │◄───│     Role       │
    │  用户    │    │  用户角色    │    │    角色        │
    └──────────┘    └──────────────┘    └───────┬────────┘
                                                │
                                       ┌───────▼────────┐
                                       │  SystemRight   │
                                       │  权限          │
                                       └────────────────┘
```

---

## 3. 模块详表设计

### 3.1 主数据管理

#### 3.1.1 工厂物理模型（已实现）

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `Enterprise` | ✅ `Enterprise.cs` | 企业档案 |
| `Site` | ✅ `Site.cs` | 工厂档案（含经纬度） |
| `Area` | ✅ `Area.cs` | 车间/区域档案 |
| `WorkCenter` | ✅ `WorkCenter.cs` | 产线/生产中心 |
| `WorkUnit` | ✅ `WorkUnit.cs` | 工站/生产单元 |
| `StorageZone` | ✅ `StorageZone.cs` | 存储区（线边/工具存储） |
| `StorageUnit` | ✅ `StorageUnit.cs` | 存储单元（行/列/排） |
| `Dimension` | ✅ `Dimension.cs` | 维度信息（行/列/排定义） |

**关键字段补充（需求 vs 现有）：**

`Site` 表需确认是否已包含 `Latitude`/`Longitude` 经纬度字段（需求文档要求）。
`StorageZone` 需确认是否有 `HasSubStorageUnit` 标记字段。

#### 3.1.2 物料主数据（已实现）

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `InventoryClass` | ✅ `InventoryClass.cs` | 存货分类 |
| `Inventory` | ✅ `Inventory.cs` | 存货档案（编码/名称/零件类型等） |
| `InventoryPackSpec` | ✅ `InventoryPackSpec.cs` | 存货包装层级及数量转换 |
| `InventoryGtin` | ✅ `InventoryGtin.cs` | 存货条码/GTIN |
| `Unit` | ✅ `Unit.cs` | 计量单位 |
| `UnitGroup` | ✅ `UnitGroup.cs` | 计量单位组 |
| `Supplier` | ✅ `Supplier.cs` | 供应商档案 |

#### 3.1.3 工艺主数据（已实现）

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `Bom` | ✅ `Bom.cs` | 产品BOM（含版本管理） |
| `BomComponent` | ✅ `BomComponent.cs` | BOM组件（含联副产品、替代料） |
| `Routing` | ✅ `Routing.cs` | 工艺路线主体（版本/状态/启停用时间） |
| `RoutingOperation` | ✅ `RoutingOperation.cs` | 工艺路线操作（绑定产线工站） |
| `RoutingOpNode` | ✅ `RoutingOpNode.cs` | 工艺路线节点/顺序 |
| `Procedure` | ✅ `Procedure.cs` | 工序主数据 |
| `UnitProcedure` | ✅ `UnitProcedure.cs` | 工艺段 |
| `ProcedureTag` | ✅ `ProcedureTag.cs` | 工序标签 |
| `WorkInstruction` | ✅ `WorkInstruction.cs` | 电子SOP/WI（含附件） |
| `TuningOrder` | ✅ `TuningOrder.cs` | 调机订单 |
| `TuningParamItem` | ✅ `TuningParamItem.cs` | 调机参数项 |

**补充说明：** 需求文档要求 SOP 支持"文本、图像及视频"，当前 `WorkInstruction` 模型通过附件机制支持，需确认是否有 `WIType` 字段区分。

#### 3.1.4 人员主数据（已实现）

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `Employee` | ✅ `Employee.cs` | 人员档案（工号/姓名） |
| `Department` | ✅ `Department.cs` | 部门/班组档案 |
| `EmployeeUser` | ✅ `EmployeeUser.cs` | 人员-用户关联表 |
| `WorkShift` | ✅ `WorkShift.cs` | 班次档案 |

**补充说明：** 需求提及"班组人员可在生成排班中进行指定"，当前 `Employee` 和 `Department` 有多对多关联吗？需确认 `Employee` 是否有 `DepartmentId` 外键。

#### 3.1.5 客商主数据（已实现）

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `Customer` | ✅ `Customer.cs` | 客户档案（含工厂/项目/关联产品） |
| `Supplier` | ✅ `Supplier.cs` | 供应商档案（含供应能力/等级） |

---

### 3.2 计划管理

#### 3.2.1 工作日历（已实现）

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `WorkingCalendar` | ✅ `WorkingCalendar.cs` | 工作日历（日期/是否工作日/班次安排） |
| `WorkingCalendarDef` | ✅ `WorkingCalendarDef.cs` | 工作日历定义 |
| `ShiftSchedule` | ✅ `ShiftSchedule.cs` | 班次排班 |
| `LaborSchedule` | ✅ `LaborSchedule.cs` | 劳动力排班 |

#### 3.2.2 生产计划/订单（已实现）

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `MfgOrder` | ✅ `MfgOrder.cs` | 制造订单 MO |
| `MfgOrderType` | ✅ `MfgOrderType.cs` | MO 类型 |
| `WorkOrder` | ✅ `WorkOrder.cs` | 生产工单 WO |
| `WorkOrderType` | ✅ `WorkOrderType.cs` | WO 类型 |
| `WorkOrderTransRcd` | ✅ `WorkOrderTransRcd.cs` | 工单状态流转记录 |
| `WorkCpltOrder` | ✅ `WorkCpltOrder.cs` | 报工单 |
| `ProdPlan` | ✅ `ProdPlan.cs` | 生产计划 |
| `ProdPlanInput` | ✅ `ProdPlanInput.cs` | 排产输入 |
| `ProdPlanOutput` | ✅ `ProdPlanOutput.cs` | 排产输出 |

#### 3.2.3 排产调度（部分缺失 🟡）

| 表名 | 现有 Model | 说明 | 状态 |
|------|-----------|------|------|
| `SchedulingPlanVersion` | ❌ 缺失 | 排产方案版本管理 | **需新建** |
| `CapacityLoadAnalysis` | ❌ 缺失 | 产能负载分析 | **需新建** |
| `ScheduleOperationLog` | ❌ 缺失 | 调度操作日志 | **需新建** |

**SchedulingPlanVersion 表定义建议：**

```sql
CREATE TABLE SchedulingPlanVersion (
    Id              SERIAL PRIMARY KEY,
    VersionNo       VARCHAR(32) NOT NULL,
    PlanName        VARCHAR(128),
    Status          VARCHAR(20) DEFAULT 'Draft',  -- Draft / Published / Archived
    GanttData       JSONB,         -- 甘特图方案数据(JSON快照)
    CreatedBy       INT NOT NULL REFERENCES "User"(UserId),
    CreatedAt       TIMESTAMP DEFAULT NOW(),
    PublishedAt     TIMESTAMP,
    ArchivedAt      TIMESTAMP,
    Memo            TEXT
);
CREATE INDEX idx_scheduling_plan_status ON SchedulingPlanVersion(Status);
```

**CapacityLoadAnalysis 表定义建议：**

```sql
CREATE TABLE CapacityLoadAnalysis (
    Id              SERIAL PRIMARY KEY,
    PlanVersionId   INT REFERENCES SchedulingPlanVersion(Id),
    WorkCenterId    INT NOT NULL REFERENCES WorkCenter(WorkCenterId),
    PeriodStart     DATE NOT NULL,
    PeriodEnd       DATE NOT NULL,
    TotalCapacity   DECIMAL(18,4),
    UsedCapacity    DECIMAL(18,4),
    LoadRate        DECIMAL(5,2),  -- 负载率百分比
    CreatedAt       TIMESTAMP DEFAULT NOW()
);
CREATE INDEX idx_cla_plan_wc ON CapacityLoadAnalysis(PlanVersionId, WorkCenterId);
```

**ScheduleOperationLog 表定义建议：**

```sql
CREATE TABLE ScheduleOperationLog (
    Id              SERIAL PRIMARY KEY,
    WorkOrderId     INT NOT NULL REFERENCES WorkOrder(WorkOrderId),
    OpType          VARCHAR(30) NOT NULL,  -- Suspend / ReleaseRes / Reschedule / Insert / Split
    OperatorId      INT NOT NULL REFERENCES "User"(UserId),
    OperatedAt      TIMESTAMP DEFAULT NOW(),
    BeforeData      JSONB,       -- 操作前工单数据快照
    AfterData       JSONB,       -- 操作后工单数据快照
    Reason          TEXT
);
CREATE INDEX idx_sol_wo ON ScheduleOperationLog(WorkOrderId);
CREATE INDEX idx_sol_time ON ScheduleOperationLog(OperatedAt);
```

---

### 3.3 生产管理 ⭐（核心业务，多处缺失 🔴）

#### 3.3.1 生产排班（部分实现）

| 表名 | 现有 Model | 状态 |
|------|-----------|------|
| 排班关联数据 | `ShiftSchedule` / `LaborSchedule` | ✅ 有基础表 |
| 排班明细表 | ❌ 缺少独立的排班记录 | **需新建** |

**建议新增表 `ProductionSchedule`：**

```sql
CREATE TABLE ProductionSchedule (
    Id              SERIAL PRIMARY KEY,
    ScheduleDate    DATE NOT NULL,
    WorkCenterId    INT NOT NULL REFERENCES WorkCenter(WorkCenterId),
    ShiftId         INT NOT NULL REFERENCES WorkShift(WorkShiftId),
    TeamId          INT NOT NULL REFERENCES Department(DepartmentId),
    Status          VARCHAR(20) DEFAULT 'Draft',  -- Draft / Published
    CreatedBy       INT REFERENCES "User"(UserId),
    CreatedAt       TIMESTAMP DEFAULT NOW(),
    PublishedAt     TIMESTAMP,
    CONSTRAINT uq_schedule UNIQUE (ScheduleDate, WorkCenterId, ShiftId)
);

-- 排班人员明细
CREATE TABLE ProductionScheduleEmployee (
    Id              SERIAL PRIMARY KEY,
    ScheduleId      INT NOT NULL REFERENCES ProductionSchedule(Id) ON DELETE CASCADE,
    EmployeeId      INT NOT NULL REFERENCES Employee(EmployeeId),
    WorkUnitId      INT REFERENCES WorkUnit(WorkUnitId),  -- 指定工位
    CONSTRAINT uq_sched_emp UNIQUE (ScheduleId, EmployeeId)
);
```

#### 3.3.2 产线开班/结班（缺失 🔴）

**`LineStartRecord`：**

```sql
CREATE TABLE LineStartRecord (
    Id              SERIAL PRIMARY KEY,
    WorkCenterId    INT NOT NULL REFERENCES WorkCenter(WorkCenterId),
    ScheduleId      INT REFERENCES ProductionSchedule(Id),
    ShiftId         INT REFERENCES WorkShift(WorkShiftId),
    StartAt         TIMESTAMP NOT NULL,
    LeaderUserId    INT NOT NULL REFERENCES "User"(UserId),
    StaffConfirmed  BOOLEAN DEFAULT FALSE,   -- 人员到岗确认
    EquipmentOk     BOOLEAN DEFAULT FALSE,   -- 设备状态正常
    MaterialReady   BOOLEAN DEFAULT FALSE,   -- 物料齐套
    Memo            TEXT,
    CreatedAt       TIMESTAMP DEFAULT NOW()
);

CREATE TABLE LineEndRecord (
    Id              SERIAL PRIMARY KEY,
    StartRecordId   INT NOT NULL REFERENCES LineStartRecord(Id),
    WorkCenterId    INT NOT NULL REFERENCES WorkCenter(WorkCenterId),
    EndAt           TIMESTAMP NOT NULL,
    LeaderUserId    INT NOT NULL REFERENCES "User"(UserId),
    ShiftSummary    TEXT,                    -- 班次总结
    ChecklistPassed BOOLEAN DEFAULT FALSE,   -- 检查项通过
    IssueNotes      TEXT,                    -- 问题记录
    CreatedAt       TIMESTAMP DEFAULT NOW()
);
```

#### 3.3.3 工艺参数校验记录（缺失）

```sql
CREATE TABLE ParamCheckRecord (
    Id              SERIAL PRIMARY KEY,
    WorkOrderId     INT NOT NULL REFERENCES WorkOrder(WorkOrderId),
    EqId            INT NOT NULL REFERENCES Eq(EqId),
    ParamName       VARCHAR(64) NOT NULL,
    StandardValue   VARCHAR(128),            -- 工艺标准值
    ActualValue     VARCHAR(128),            -- IoT 采集值
    IsMatch         BOOLEAN,                 -- 是否一致
    CheckedBy       INT REFERENCES "User"(UserId),
    CheckedAt       TIMESTAMP DEFAULT NOW(),
    Memo TEXT
);
CREATE INDEX idx_pcr_wo ON ParamCheckRecord(WorkOrderId);
CREATE INDEX idx_pcr_eq ON ParamCheckRecord(EqId);
```

#### 3.3.4 生产返工记录（缺失）

```sql
CREATE TABLE ReworkRecord (
    Id              SERIAL PRIMARY KEY,
    ReworkOrderNo   VARCHAR(64) NOT NULL,     -- 返工工单号
    OriginWorkOrderId INT REFERENCES WorkOrder(WorkOrderId),  -- 原工单
    ProductId       INT NOT NULL REFERENCES Inventory(InventoryId),
    ReworkQty       INT NOT NULL,
    FoundAtOp       VARCHAR(64),              -- 发现工序
    ReworkAtOp      VARCHAR(64),              -- 返工工序
    DefectCode      VARCHAR(32),              -- 不良原因代码
    DefectId        INT REFERENCES InspDefect(InspDefectId),
    OperatorId      INT REFERENCES Employee(EmployeeId),
    ReworkedAt      TIMESTAMP DEFAULT NOW(),
    Result          VARCHAR(20),              -- Success / Failed / Scrapped
    Memo            TEXT
);
CREATE INDEX idx_rr_wo ON ReworkRecord(OriginWorkOrderId);
```

#### 3.3.5 产线叫料/收料（部分实现 → 需新增闭环表）

当前后端已有 `MaterialReq`/`MaterialReqDetail`（物料需求）基础表，需增加闭环状态流转：

**`MaterialCallTask`：**

```sql
CREATE TABLE MaterialCallTask (
    Id              SERIAL PRIMARY KEY,
    CallNo          VARCHAR(64) NOT NULL,     -- 叫料编号
    WorkOrderId     INT REFERENCES WorkOrder(WorkOrderId),
    MaterialReqId   INT REFERENCES MaterialReq(MaterialReqId),
    WorkCenterId    INT REFERENCES WorkCenter(WorkCenterId),
    InventoryId     INT NOT NULL REFERENCES Inventory(InventoryId),
    RequiredQty     DECIMAL(18,4) NOT NULL,
    DeliveredQty    DECIMAL(18,4) DEFAULT 0,
    Status          VARCHAR(20) DEFAULT 'Pending',  -- Pending / Delivering / Delivered / Cancelled
    RequestedBy     INT REFERENCES "User"(UserId),
    RequestedAt     TIMESTAMP DEFAULT NOW(),
    DeliveredAt     TIMESTAMP,
    ReceivedBy      INT REFERENCES "User"(UserId),
    Memo            TEXT
);
CREATE INDEX idx_mct_status ON MaterialCallTask(Status);
CREATE INDEX idx_mct_wo ON MaterialCallTask(WorkOrderId);
```

#### 3.3.6 生产扣料记录（缺失业务表 🔴）

当前有 `OnsiteCurrentStock`/`OnsiteStockRecord` 现场库存基础表，但缺少**按工单扣料的业务记录**：

```sql
CREATE TABLE MaterialConsumption (
    Id              SERIAL PRIMARY KEY,
    WorkOrderId     INT NOT NULL REFERENCES WorkOrder(WorkOrderId),
    InventoryId     INT NOT NULL REFERENCES Inventory(InventoryId),
    ConsumedQty     DECIMAL(18,4) NOT NULL,
    ConsumptionMode VARCHAR(20) NOT NULL,  -- Backflush / TimedIoT / ScanRealtime
    BomComponentId  INT REFERENCES BomComponent(BomComponentId),
    WorkReportId    INT REFERENCES WorkCpltOrder(WorkCpltOrderId),  -- 倒冲关联报工
    ConsumedAt      TIMESTAMP DEFAULT NOW(),
    BatchNo         VARCHAR(64)            -- 批次号（实时扣料使用）
);
CREATE INDEX idx_mc_wo ON MaterialConsumption(WorkOrderId);
CREATE INDEX idx_mc_inv ON MaterialConsumption(InventoryId);
CREATE INDEX idx_mc_time ON MaterialConsumption(ConsumedAt);
```

#### 3.3.7 生产退料记录（缺失）

```sql
CREATE TABLE MaterialReturn (
    Id              SERIAL PRIMARY KEY,
    WorkOrderId     INT NOT NULL REFERENCES WorkOrder(WorkOrderId),
    InventoryId     INT NOT NULL REFERENCES Inventory(InventoryId),
    ReturnQty       DECIMAL(18,4) NOT NULL,
    ReturnReason    VARCHAR(256),
    ReturnedBy      INT REFERENCES "User"(UserId),
    ReturnedAt      TIMESTAMP DEFAULT NOW(),
    OnsiteStockRecordId INT REFERENCES OnsiteStockRecord(Id)  -- 关联线边库存流水
);
CREATE INDEX idx_mr_wo ON MaterialReturn(WorkOrderId);
```

#### 3.3.8 标签打印记录（缺失）

```sql
CREATE TABLE LabelPrintLog (
    Id              SERIAL PRIMARY KEY,
    WorkOrderId     INT REFERENCES WorkOrder(WorkOrderId),
    InventoryId     INT REFERENCES Inventory(InventoryId),
    TemplateId      INT REFERENCES PrintTemplate(PrintTemplateId),
    LabelType       VARCHAR(20),              -- Standard / Customer / Internal
    PrintQty        INT DEFAULT 1,
    PrintedBy       INT REFERENCES "User"(UserId),
    PrintedAt       TIMESTAMP DEFAULT NOW()
);
CREATE INDEX idx_lpl_wo ON LabelPrintLog(WorkOrderId);
```

#### 3.3.9 停线记录（缺失）

```sql
CREATE TABLE DowntimeRecord (
    Id              SERIAL PRIMARY KEY,
    WorkCenterId    INT NOT NULL REFERENCES WorkCenter(WorkCenterId),
    WorkUnitId      INT REFERENCES WorkUnit(WorkUnitId),
    StartAt         TIMESTAMP NOT NULL,
    EndAt           TIMESTAMP,
    DurationMinutes INT,                       -- 停线时长（分钟）
    ReasonCategory  VARCHAR(30) NOT NULL,      -- Equipment / Material / Quality / MoldChange / Other
    Responsibility  VARCHAR(64),
    AndonTaskId     INT REFERENCES AndonTask(Id),  -- 关联安灯
    Action          TEXT,
    CreatedBy       INT REFERENCES "User"(UserId),
    CreatedAt       TIMESTAMP DEFAULT NOW()
);
CREATE INDEX idx_dr_wc ON DowntimeRecord(WorkCenterId);
CREATE INDEX idx_dr_time ON DowntimeRecord(StartAt, EndAt);
```

#### 3.3.10 班组产量统计（缺失）

```sql
CREATE TABLE TeamDailyOutput (
    Id              SERIAL PRIMARY KEY,
    OutputDate      DATE NOT NULL,
    TeamId          INT NOT NULL REFERENCES Department(DepartmentId),
    WorkCenterId    INT NOT NULL REFERENCES WorkCenter(WorkCenterId),
    ShiftId         INT REFERENCES WorkShift(WorkShiftId),
    GoodQty         INT DEFAULT 0,
    DefectQty       INT DEFAULT 0,
    TotalQty        INT DEFAULT 0,
    CreatedAt       TIMESTAMP DEFAULT NOW(),
    UpdatedAt       TIMESTAMP,
    CONSTRAINT uq_team_output UNIQUE (OutputDate, TeamId, WorkCenterId, ShiftId)
);
```

---

### 3.4 工具/模具管理（已实现 ✅ 覆盖完整）

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `Tooling` | ✅ `Tooling.cs` | 工具档案（编号/名称/类型/寿命/累计次数等） |
| `ToolingType` | ✅ `ToolingType.cs` | 工具类型 |
| `ToolingSize` | ✅ `ToolingSize.cs` | 工具尺寸 |
| `ToolingLifetime` | ✅ `ToolingLifetime.cs` | 工具寿命 |
| `ToolingStorageZone` | ✅ `ToolingStorageZone.cs` | 工具存储区位（四级定位） |
| `ToolingCurrentStock` | ✅ `ToolingCurrentStock.cs` | 工具当前库存 |
| `ToolingStockRecord` | ✅ `ToolingStockRecord.cs` | 工具出入库台账 |
| `ToolingSetupRecord` | ✅ `ToolingSetupRecord.cs` | 工具上下机记录 |

**补充说明：** 工具管理模块在需求文档中对应"工具管理/模具管理"，后端已实现完整的 8 张表。前端也有 23 个模具管理页面。**此模块无需新增表。**

---

### 3.5 质量管理

#### 3.5.1 已实现的部分

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `InspDefect` | ✅ `InspDefect.cs` | 不良原因/缺陷代码 |
| `InspItem` | ✅ `InspItem.cs` | 检验项目 |
| `InspItemDefect` | ✅ `InspItemDefect.cs` | 检验项目-缺陷关联 |
| `Sip` | ✅ `Sip.cs` | 检验规程（含检验环节 IQC/IPQC/FQC/OQC） |
| `SipProp` | ✅ `SipProp.cs` | SIP 属性 |
| `SipInspItem` | ✅ `SipInspItem.cs` | SIP 检验项目明细 |
| `SipToolingAsgmt` | ✅ `SipToolingAsgmt.cs` | SIP 检测器具分配 |
| `InspOrder` | ✅ `InspOrder.cs` | 检验单（通用，含 Start/Save/Submit/Review/Close 状态） |
| `InspOrderItem` | ✅ `InspOrderItem.cs` | 检验单项 |
| `InspOrderDefect` | ✅ `InspOrderDefect.cs` | 检验单缺陷记录 |
| `SamplingPlan` | ✅ `SamplingPlan.cs` | 抽样计划 |
| `SamplingPlanByDefect` | ✅ `SamplingPlanByDefect.cs` | 按缺陷的抽样计划 |

#### 3.5.2 缺失表 🟡

**`ControlPlan`（控制计划）— P1 级缺失：**

```sql
CREATE TABLE ControlPlan (
    Id                  SERIAL PRIMARY KEY,
    PlanNo              VARCHAR(64) NOT NULL,       -- 控制计划编号
    Version             VARCHAR(16) NOT NULL,       -- 版本号
    InventoryId         INT NOT NULL REFERENCES Inventory(InventoryId),  -- 关联产品
    WorkCenterId        INT REFERENCES WorkCenter(WorkCenterId),  -- 适用产线
    WorkUnitId          INT REFERENCES WorkUnit(WorkUnitId),       -- 适用工站
    Status              VARCHAR(20) DEFAULT 'Draft',   -- Draft / Published / Obsoleted
    EffectiveFrom       DATE,
    EffectiveTo         DATE,
    ControlCharacteristic TEXT,                     -- 控制特性描述
    SpecUpperLimit      VARCHAR(64),
    SpecLowerLimit      VARCHAR(64),
    MeasureMethod       TEXT,                       -- 测量方法/工具
    SamplingFreq        VARCHAR(32),                -- 抽样频率 (PerBatch / PerHour / PerDay)
    SamplingQty         INT,                        -- 抽样数量
    ControlMethod       VARCHAR(64),                -- 控制方法 (SPC / Manual)
    ReactionPlan        TEXT,                       -- 反应计划（超限处理预案）
    CreatedBy           INT REFERENCES "User"(UserId),
    CreatedAt           TIMESTAMP DEFAULT NOW(),
    UpdatedAt           TIMESTAMP,
    CONSTRAINT uq_cp_version UNIQUE (PlanNo, Version)
);

-- 控制计划关联检验项目
CREATE TABLE ControlPlanInspItem (
    Id              SERIAL PRIMARY KEY,
    ControlPlanId   INT NOT NULL REFERENCES ControlPlan(Id) ON DELETE CASCADE,
    InspItemId      INT NOT NULL REFERENCES InspItem(InspItemId),
    SortOrder       INT DEFAULT 0,
    CONSTRAINT uq_cp_item UNIQUE (ControlPlanId, InspItemId)
);
```

**`SPCData` — 缺失（部分功能在 PerfAnalysis）：**

```sql
CREATE TABLE SPCData (
    Id              SERIAL PRIMARY KEY,
    ControlPlanId   INT REFERENCES ControlPlan(Id),
    InspItemId      INT NOT NULL REFERENCES InspItem(InspItemId),
    SampleTime      TIMESTAMP NOT NULL,
    SubgroupId      INT,                        -- 子组编号
    SampleValues    JSONB,                     -- 子组内各样本值
    XBar            DECIMAL(18,6),              -- 均值
    R               DECIMAL(18,6),              -- 极差
    S               DECIMAL(18,6),              -- 标准差
    UCL             DECIMAL(18,6),              -- 上控制限
    LCL             DECIMAL(18,6),              -- 下控制限
    CL              DECIMAL(18,6),              -- 中心线
    Cp              DECIMAL(10,4),              -- 过程能力指数
    Cpk             DECIMAL(10,4),
    Pp              DECIMAL(10,4),
    Ppk             DECIMAL(10,4),
    IsOutOfControl  BOOLEAN DEFAULT FALSE,      -- 是否判异
    AlarmRule       VARCHAR(64),                -- 触发的判异规则
    CreatedAt       TIMESTAMP DEFAULT NOW()
);
SELECT create_hypertable('SPCData', 'SampleTime', if_not_exists => TRUE);
CREATE INDEX idx_spc_item ON SPCData(InspItemId, SampleTime DESC);
```

**`TraceabilityLink`（质量追溯关联）— 缺失：**

```sql
CREATE TABLE TraceabilityLink (
    Id                  SERIAL PRIMARY KEY,
    ProductBatchNo      VARCHAR(64) NOT NULL,      -- 成品批次号
    WorkOrderId         INT REFERENCES WorkOrder(WorkOrderId),
    InventoryId         INT NOT NULL REFERENCES Inventory(InventoryId),
    MaterialBatchNo     VARCHAR(64),               -- 原材料批次号
    SupplierId          INT REFERENCES Supplier(SupplierId),
    InspOrderId         INT REFERENCES InspOrder(InspOrderId),  -- 检验记录
    EmployeeId          INT REFERENCES Employee(EmployeeId),    -- 操作人员
    EqId                INT REFERENCES Eq(EqId),                -- 使用设备
    OperationStep       VARCHAR(64),               -- 工序
    CreatedAt           TIMESTAMP DEFAULT NOW()
);
CREATE INDEX idx_tl_product ON TraceabilityLink(ProductBatchNo);
CREATE INDEX idx_tl_material ON TraceabilityLink(MaterialBatchNo);
CREATE INDEX idx_tl_wo ON TraceabilityLink(WorkOrderId);
```

---

### 3.6 设备管理

#### 3.6.1 已实现的部分

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `Eq` | ✅ `Eq.cs` | 设备档案（编号/名称/类型/规格等） |
| `EqClass` | ✅ `EqClass.cs` | 设备分类 |
| `EqGroup` | ✅ `EqGroup.cs` | 设备组 |
| `EqGroupToEq` | ✅ `EqGroupToEq.cs` | 设备组-设备关联 |

#### 3.6.2 缺失表（保养/维修）🔴

**`MaintenancePlan`（设备保养计划）：**

```sql
CREATE TABLE MaintenancePlan (
    Id                  SERIAL PRIMARY KEY,
    PlanNo              VARCHAR(64) NOT NULL,
    EqId                INT NOT NULL REFERENCES Eq(EqId),
    PlanType            VARCHAR(20) NOT NULL,   -- Daily / Weekly / Monthly / Quarterly / Yearly / CountBased
    IsOutsource         BOOLEAN DEFAULT FALSE,  -- 是否委外
    TriggerInterval     INT,                    -- 时间周期（天）
    TriggerCount        INT,                    -- 次数触发（如每冲压1000次）
    AdvanceNoticeDays   INT DEFAULT 3,          -- 提前通知天数
    AssignedTo          INT REFERENCES "User"(UserId),       -- 维护人员
    AssignedToAlt       INT REFERENCES "User"(UserId),       -- 备选维护人员
    Status              VARCHAR(20) DEFAULT 'Active',         -- Active / Paused / Stopped
    LastTriggeredAt     TIMESTAMP,
    NextTriggerAt       TIMESTAMP,
    CreatedAt           TIMESTAMP DEFAULT NOW(),
    UpdatedAt           TIMESTAMP
);
CREATE INDEX idx_mp_eq ON MaintenancePlan(EqId);
CREATE INDEX idx_mp_next ON MaintenancePlan(NextTriggerAt) WHERE Status = 'Active';
```

**`MaintenanceTemplate`（保养模板 — 主任务+子任务）：**

```sql
CREATE TABLE MaintenanceTemplate (
    Id                  SERIAL PRIMARY KEY,
    TemplateName        VARCHAR(128) NOT NULL,
    EqClassId           INT REFERENCES EqClass(EqClassId),   -- 适用设备类型
    Description         TEXT,
    CreatedAt           TIMESTAMP DEFAULT NOW()
);

CREATE TABLE MaintenanceTemplateItem (
    Id                  SERIAL PRIMARY KEY,
    TemplateId          INT NOT NULL REFERENCES MaintenanceTemplate(Id) ON DELETE CASCADE,
    ItemName            VARCHAR(128) NOT NULL,     -- 如"更换润滑油"
    ItemDescription     TEXT,
    IsRequired          BOOLEAN DEFAULT TRUE,
    SortOrder           INT DEFAULT 0
);
```

**`MaintenanceOrder`（保养工单）：**

```sql
CREATE TABLE MaintenanceOrder (
    Id                  SERIAL PRIMARY KEY,
    OrderNo             VARCHAR(64) NOT NULL,
    EqId                INT NOT NULL REFERENCES Eq(EqId),
    PlanId              INT REFERENCES MaintenancePlan(Id),
    TemplateId          INT REFERENCES MaintenanceTemplate(Id),
    Status              VARCHAR(20) DEFAULT 'Created',  -- Created / InProgress / Completed / Cancelled
    AssignedTo          INT REFERENCES "User"(UserId),
    CreatedBy           INT REFERENCES "User"(UserId),
    CreatedAt           TIMESTAMP DEFAULT NOW(),
    StartedAt           TIMESTAMP,
    CompletedAt         TIMESTAMP,
    Memo                TEXT
);
CREATE INDEX idx_mo_eq ON MaintenanceOrder(EqId);
CREATE INDEX idx_mo_status ON MaintenanceOrder(Status);

-- 保养子任务执行项
CREATE TABLE MaintenanceOrderItem (
    Id                  SERIAL PRIMARY KEY,
    MaintenanceOrderId  INT NOT NULL REFERENCES MaintenanceOrder(Id) ON DELETE CASCADE,
    ItemName            VARCHAR(128) NOT NULL,
    IsCompleted         BOOLEAN DEFAULT FALSE,
    CompletedBy         INT REFERENCES "User"(UserId),
    CompletedAt         TIMESTAMP,
    FindingNotes        TEXT,
    PhotoAttachments    JSONB,                   -- 图片附件路径列表
    SparePartUsed       JSONB,                   -- 备件消耗 [{partId, qty}]
    SortOrder           INT DEFAULT 0
);
```

**`RepairTask`（设备维修任务）：**

```sql
CREATE TABLE RepairTask (
    Id                  SERIAL PRIMARY KEY,
    TaskNo              VARCHAR(64) NOT NULL,
    EqId                INT NOT NULL REFERENCES Eq(EqId),
    ReportedBy          INT NOT NULL REFERENCES "User"(UserId),     -- 报修人
    ReportedAt          TIMESTAMP DEFAULT NOW(),
    FaultDescription    TEXT NOT NULL,              -- 故障现象描述
    UrgencyLevel        VARCHAR(4) DEFAULT 'P2',    -- P0 / P1 / P2
    ExpectedFixTime     TIMESTAMP,
    Source              VARCHAR(20) DEFAULT 'Manual',  -- Manual / Andon
    AndonTaskId         INT REFERENCES AndonTask(Id),
    Status              VARCHAR(20) DEFAULT 'Pending',  -- Pending / InProgress / QCVerify / Closed
    AssignedTo          INT REFERENCES "User"(UserId),
    CreatedAt           TIMESTAMP DEFAULT NOW()
);
CREATE INDEX idx_rt_eq ON RepairTask(EqId);
CREATE INDEX idx_rt_status ON RepairTask(Status);
```

**`RepairRecord`（维修记录）：**

```sql
CREATE TABLE RepairRecord (
    Id                  SERIAL PRIMARY KEY,
    RepairTaskId        INT NOT NULL REFERENCES RepairTask(Id) ON DELETE CASCADE,
    CauseCategory       VARCHAR(30),              -- Human / Aging / Electrical / Mechanical / Other
    ProcessDescription  TEXT,
    PartsReplaced       JSONB,                    -- [{InventoryId, Qty}]
    BeforePhoto         JSONB,                    -- 维修前照片路径
    AfterPhoto          JSONB,                    -- 维修后照片路径
    LaborHours          DECIMAL(10,2),
    RecordedBy          INT REFERENCES "User"(UserId),
    RecordedAt          TIMESTAMP DEFAULT NOW()
);

-- 维修确认
CREATE TABLE RepairConfirmation (
    Id                  SERIAL PRIMARY KEY,
    RepairTaskId        INT NOT NULL REFERENCES RepairTask(Id) ON DELETE CASCADE,
    ConfirmedBy         INT NOT NULL REFERENCES "User"(UserId),   -- QC 确认人
    ConfirmedAt         TIMESTAMP DEFAULT NOW(),
    ParamCheckOk        BOOLEAN DEFAULT FALSE,     -- 运行参数正常
    SafetyCheckOk       BOOLEAN DEFAULT FALSE,     -- 安全装置完好
    AreaCleaned         BOOLEAN DEFAULT FALSE,     -- 维修区清理
    Result              VARCHAR(20) NOT NULL,      -- Approved / Rejected
    Memo                TEXT
);
```

---

### 3.7 安灯管理（部分缺失 🟡）

| 表名 | 现有 Model | 状态 |
|------|-----------|------|
| `Alarm` | ✅ `Alarm.cs` | 报警定义（通用报警） |
| `AndonAlarmSetting` | ✅ `AndonAlarmSetting.cs` | 安灯报警设置 |
| `AlarmStatus` | ✅ `AlarmStatus.cs` | 报警状态（含安灯任务状态） |
| `AndonTypeConfig` | ❌ 缺失 | 安灯类型配置 | **需新建** |
| `AndonResponseConfig` | ❌ 缺失（含于 AndonAlarmSetting？） | 需确认 |
| `AndonTask` | ❌ 缺失独立表 | 安灯任务全生命周期 | **需新建** |

**`AndonTypeConfig`：**

```sql
CREATE TABLE AndonTypeConfig (
    Id              SERIAL PRIMARY KEY,
    TypeCode        VARCHAR(20) NOT NULL,        -- Equipment / Quality / Personnel / Material / Other
    TypeName        VARCHAR(64) NOT NULL,
    IconUrl         VARCHAR(256),
    IsActive        BOOLEAN DEFAULT TRUE,
    SortOrder       INT DEFAULT 0
);
```

**`AndonTask`（安灯任务表 — 核心）：**

```sql
CREATE TABLE AndonTask (
    Id              SERIAL PRIMARY KEY,
    TaskNo          VARCHAR(64) NOT NULL,
    AndonTypeId     INT NOT NULL REFERENCES AndonTypeConfig(Id),
    WorkUnitId      INT REFERENCES WorkUnit(WorkUnitId),      -- 触发工站
    EqId            INT REFERENCES Eq(EqId),                  -- 关联设备（设备安灯）
    WorkOrderId     INT REFERENCES WorkOrder(WorkOrderId),    -- 关联工单
    InitiatedBy     INT REFERENCES "User"(UserId),            -- 发起人（手动）
    InitiatedAt     TIMESTAMP DEFAULT NOW(),
    Status          VARCHAR(20) DEFAULT 'Pending',  -- Pending / Arrived / Completed / Escalated
    ResponderId     INT REFERENCES "User"(UserId),            -- 响应人
    ArrivedAt       TIMESTAMP,                    -- 到场时间
    ResponseMinutes INT,                           -- 响应时长（分钟）
    CompletedAt     TIMESTAMP,                    -- 完成时间
    HandleMinutes   INT,                           -- 处理时长（分钟）
    IsEscalated     BOOLEAN DEFAULT FALSE,         -- 是否超时升级
    EscalatedTo     INT REFERENCES "User"(UserId), -- 升级通知人
    Memo            TEXT,
    CreatedAt       TIMESTAMP DEFAULT NOW()
);
CREATE INDEX idx_at_status ON AndonTask(Status);
CREATE INDEX idx_at_type ON AndonTask(AndonTypeId);
CREATE INDEX idx_at_time ON AndonTask(InitiatedAt);
```

---

### 3.8 系统管理（已实现 ✅）

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `User` | ✅ `User.cs` | 用户（账号/密码/状态/有效期等） |
| `Role` | ✅ `Role.cs` | 角色 |
| `UserRole` | ✅ `UserRole.cs` | 用户角色关联 |
| `SystemRight` | ✅ `SystemRight.cs` | 系统权限 |
| `SystemFunction` | ✅ `SystemFunction.cs` | 系统功能 |
| `SystemModule` | ✅ `SystemModule.cs` | 系统模块 |
| `SystemSetting` | ✅ `SystemSetting.cs` | 系统设置 |
| `NavItem` | ✅ `NavItem.cs` | 导航菜单 |
| `OrderNoCfg` | ✅ `OrderNoCfg.cs` | 单据编码规则 |
| `PrintTemplate` | ✅ `PrintTemplate.cs` | 打印模板 |
| `Log` | ✅ `Log.cs` | 操作日志 |
| `Attachment` | ✅ `Attachment.cs` | 附件管理（通用） |
| `UiTable` / `UiColumn` / `UiSetting` | ✅ | UI 个性化设置 |

---

### 3.9 IoT 数据采集（已实现 ✅）

| 表名 | 现有 Model | 说明 |
|------|-----------|------|
| `Channel` | ✅ `Channel.cs` | 通讯通道 |
| `Device` | ✅ `Device.cs` | IoT 设备 |
| `DeviceType` | ✅ `DeviceType.cs` | 设备类型 |
| `DeviceTagTmpl` | ✅ `DeviceTagTmpl.cs` | 标签模板 |
| `Tag` | ✅ `Tag.cs` | 标签点位定义 |
| `ts_tag_orig` | ✅ TimescaleDB | 原始采集数据（时序表） |
| `ts_alarm` | ✅ TimescaleDB | 报警时序数据 |
| `Meter` / `MeterNode` | ✅ | 能源仪表 |

**南向接口协议支持（已实现）：**
- `ModbusTcpSbi` / `ModbusRtuSbi`
- `OpcUaClientSbi` / `OpcUaServer`
- `MqttClientSbi` / `MqttServerNbi`
- `Dlt645_2007MasterSbi`（电表协议）
- `LsxinMqttClientSbi` / `LaoMaMqttClientSbi`（自定义协议）

---

### 3.10 系统集成（缺失 🟡）

| 表名 | 说明 | 状态 |
|------|------|------|
| ERP 中间表 | TipTop ERP 数据同步 | **需新建** |

建议通过创建**中间表（Integration Staging Table）** 模式实现 ERP 集成：

```sql
-- ERP → MES 数据同步中间表
CREATE TABLE IntegrationStaging (
    Id                  SERIAL PRIMARY KEY,
    InterfaceId         VARCHAR(32) NOT NULL,    -- 接口编号
    Direction           VARCHAR(4) NOT NULL,      -- ERP→MES / MES→ERP
    DataCategory        VARCHAR(32) NOT NULL,     -- Material / BOM / Customer / Supplier / MPS / Quality
    Payload             JSONB NOT NULL,           -- 实际同步数据
    Status              VARCHAR(20) DEFAULT 'Pending',  -- Pending / Processing / Success / Failed
    ErrorMessage        TEXT,
    CreatedAt           TIMESTAMP DEFAULT NOW(),
    ProcessedAt         TIMESTAMP,
    RetryCount          INT DEFAULT 0
);
CREATE INDEX idx_is_status ON IntegrationStaging(Status);
CREATE INDEX idx_is_category ON IntegrationStaging(DataCategory);
CREATE INDEX idx_is_direction ON IntegrationStaging(Direction);

-- ERP 接口配置
CREATE TABLE IntegrationConfig (
    Id                  SERIAL PRIMARY KEY,
    InterfaceId         VARCHAR(32) NOT NULL UNIQUE,
    InterfaceName       VARCHAR(128) NOT NULL,
    DataDirection       VARCHAR(4) NOT NULL,
    SyncFrequency       VARCHAR(20),              -- RealTime / Periodic(Minute) / Daily / Manual
    SourceTable         VARCHAR(64),
    TargetEntity        VARCHAR(64),
    FieldMapping        JSONB,                    -- 字段映射规则
    IsActive            BOOLEAN DEFAULT TRUE,
    LastSyncAt          TIMESTAMP,
    CreatedAt           TIMESTAMP DEFAULT NOW()
);
```

---

## 4. 现有模型覆盖度分析

| 模块 | 需求实体数 | 已实现 | 缺失 | 覆盖度 |
|------|-----------|--------|------|--------|
| 主数据管理 | 19 | 19 | 0 | **100%** ✅ |
| 计划管理 | 6 | 3 | 3 | 50% 🟡 |
| 生产管理 | 15 | 2 | 13 | **13% 🔴** |
| 工具管理 | 5 | 5 | 0 | **100%** ✅ |
| 质量管理 | 9 | 5 | 4 | 56% 🟡 |
| 设备管理 | 8 | 1 | 7 | **13% 🔴** |
| 安灯管理 | 3 | 1 | 2 | 33% 🔴 |
| 系统管理 | 6 | 6 | 0 | **100%** ✅ |
| IoT 数据采集 | 3 | 3 | 0 | **100%** ✅ |
| 系统集成 | 2 | 0 | 2 | 0% 🟡 |
| **总计** | **76** | **45** | **31** | **59%** |

### 覆盖度热力图

```
主数据管理  ████████████████████████████████████████████ 100%
计划管理    ████████████████████░░░░░░░░░░░░░░░░░░░░░░░░  50%
生产管理    ████░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░  13% 🔴
工具管理    ████████████████████████████████████████████ 100%
质量管理    ████████████████████████░░░░░░░░░░░░░░░░░░░░  56% 🟡
设备管理    ████░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░  13% 🔴
安灯管理    ████████████░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░  33% 🔴
系统管理    ████████████████████████████████████████████ 100%
IoT采集     ████████████████████████████████████████████ 100%
系统集成    ░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░   0% 🟡
```

---

## 5. 缺失表清单及建表优先级

| 优先级 | 模块 | 缺失表 | 建议顺序 |
|--------|------|--------|---------|
| 🔴 P0 | 生产管理 | `LineStartRecord`, `LineEndRecord` | 1 |
| 🔴 P0 | 生产管理 | `MaterialConsumption` | 2 |
| 🔴 P0 | 生产管理 | `ProductionSchedule`, `ProductionScheduleEmployee` | 3 |
| 🔴 P0 | 设备管理 | `MaintenancePlan`, `MaintenanceOrder`, `MaintenanceOrderItem` | 4 |
| 🔴 P0 | 设备管理 | `RepairTask`, `RepairRecord`, `RepairConfirmation` | 5 |
| 🟡 P1 | 生产管理 | `ReworkRecord` | 6 |
| 🟡 P1 | 生产管理 | `MaterialCallTask`, `LineReceivingRecord` | 7 |
| 🟡 P1 | 生产管理 | `MaterialReturn` | 8 |
| 🟡 P1 | 质量管理 | `ControlPlan`, `ControlPlanInspItem` | 9 |
| 🟡 P1 | 质量管理 | `SPCData` | 10 |
| 🟡 P1 | 质量管理 | `TraceabilityLink` | 11 |
| 🟡 P1 | 安灯管理 | `AndonTask`, `AndonTypeConfig` | 12 |
| 🟡 P1 | 计划管理 | `SchedulingPlanVersion`, `CapacityLoadAnalysis` | 13 |
| 🟡 P1 | 生产管理 | `ParamCheckRecord` | 14 |
| 🟡 P1 | 生产管理 | `LabelPrintLog` | 15 |
| 🟡 P1 | 生产管理 | `DowntimeRecord`, `TeamDailyOutput` | 16 |
| 🟡 P1 | 计划管理 | `ScheduleOperationLog` | 17 |
| 🟢 P2 | 系统集成 | `IntegrationStaging`, `IntegrationConfig` | 18 |
| 🟢 P2 | 生产管理 | `LineSideStock`（现有 OnsiteCurrentStock 可替代） | — |

**总计需新增：31 张表**

---

## 6. 核心索引策略

### 6.1 通用规则

| 场景 | 索引策略 |
|------|---------|
| 主键 | `SERIAL PRIMARY KEY`（自增整数） |
| 外键 | 自动建 B-tree 索引 |
| 业务唯一键 | `UNIQUE` 约束（如单据编号、编码规则） |
| 状态查询 | 过滤索引 `WHERE Status = 'Active'` |
| 时间范围查询 | B-tree 索引（PostgreSQL 对时间范围查询优化良好） |
| 排序列 | 覆盖索引 `(SortCol1, SortCol2)` |
| JSONB 查询 | GIN 索引 |

### 6.2 高频查询索引建议

```sql
-- 工单查询
CREATE INDEX idx_wo_status ON WorkOrder(Status);
CREATE INDEX idx_wo_mo ON WorkOrder(MfgOrderId);
CREATE INDEX idx_wo_workcenter ON WorkOrder(WorkCenterId, PlannedStartDate);

-- 报工查询
CREATE INDEX idx_wco_wo ON WorkCpltOrder(WorkOrderId);
CREATE INDEX idx_wco_time ON WorkCpltOrder(ReportedAt);

-- 检验单查询
CREATE INDEX idx_io_status ON InspOrder(Status);
CREATE INDEX idx_io_type ON InspOrder(InspType);
CREATE INDEX idx_io_wo ON InspOrder(WorkOrderId);
CREATE INDEX idx_io_inventory ON InspOrder(InventoryId);

-- IoT 时序数据
SELECT add_compression_policy('ts_tag_orig', INTERVAL '7 days');
SELECT add_retention_policy('ts_tag_orig', INTERVAL '365 days');

-- 安灯任务
CREATE INDEX idx_at_workunit ON AndonTask(WorkUnitId, InitiatedAt DESC);
```

### 6.3 TimescaleDB 时序数据优化

```sql
-- 已有时序表
SELECT create_hypertable('ts_tag_orig', 'time', if_not_exists => TRUE);
SELECT create_hypertable('ts_alarm', 'time', if_not_exists => TRUE);

-- 新增 SPC 数据时序化
SELECT create_hypertable('SPCData', 'SampleTime', if_not_exists => TRUE);

-- 压缩策略（降低存储成本）
SELECT add_compression_policy('SPCData', INTERVAL '30 days');
```

---

## 7. 附录: 命名规范

### 表名命名规则

| 类别 | 规则 | 示例 |
|------|------|------|
| 业务实体 | 帕斯卡命名（首字母大写） | `WorkOrder`, `MfgOrder`, `InspOrder` |
| 关联表 | 两个实体名组合 | `UserRole`, `EqGroupToEq`, `SipInspItem` |
| 时序表 | `ts_` 前缀 | `ts_tag_orig`, `ts_alarm` |
| 中间表/集成 | 描述性名称 | `IntegrationStaging`, `IntegrationConfig` |

### 列名命名规则

| 类别 | 规则 | 示例 |
|------|------|------|
| 主键 | `Id`（自增）或 `{Entity}Id` | `WorkOrderId` |
| 外键 | `{ReferencedTable}Id` | `WorkCenterId`, `EqId` |
| 时间戳 | `{Event}At` | `CreatedAt`, `CompletedAt` |
| 布尔值 | `Is{Property}` / `Has{Property}` | `IsActive`, `HasChildren` |
| 状态 | `Status` | `Status VARCHAR(20)` |
| 数量 | `{Noun}Qty 或 {Noun}Count` | `PrintQty`, `RetryCount` |

### 数据类型选择指南

| 数据类型 | 使用场景 | 示例 |
|---------|---------|------|
| `SERIAL` | 自增主键 | `Id SERIAL PRIMARY KEY` |
| `VARCHAR(20-64)` | 编码/状态/类型 | `Status VARCHAR(20)` |
| `VARCHAR(128-256)` | 名称/简短描述 | `PlanName VARCHAR(128)` |
| `TEXT` | 长文本 | `FaultDescription TEXT` |
| `INT` | 整数数量/ID引用 | `PrintQty INT` |
| `DECIMAL(18,4)` | 金额/数量/率 | `ConsumedQty DECIMAL(18,4)` |
| `DECIMAL(10,4)` | 统计指数 | `Cp DECIMAL(10,4)` |
| `BOOLEAN` | 标志位 | `IsActive BOOLEAN` |
| `TIMESTAMP` | 时间点 | `CreatedAt TIMESTAMP DEFAULT NOW()` |
| `DATE` | 日期 | `OutputDate DATE` |
| `JSONB` | 动态结构/快照 | `GanttData JSONB` |

---

> **文档版本**: v1.0 | **最后更新**: 2026-06-03
> **作者**: Hermes Agent | **数据库**: PostgreSQL 16 + TimescaleDB 2.x
> **关联文件**: `Requirements.md`, `SRS.md`, `ScutumContext.cs` (OnModelCreating)

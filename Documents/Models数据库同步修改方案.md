# Models 数据库同步修改方案

> 生成时间：2026-06-05  
> 数据源：`Scutum2`（public schema，`121.41.237.41:9001`）  
> Scaffold 脚本：`_scaffold_models.ps1`

---

## 1. 已完成（P0）

已通过 `_scaffold_models.ps1` 从数据库重新生成 `Scutum.Data.Models`：

| 项 | 变更前 | 变更后 |
|---|---|---|
| 实体文件数 | 202 | **194**（193 实体 + `ScutumContext`） |
| `ScutumContext` | 保留自定义 ctor / `OnConfiguring` / `NoLock` / `WithLock` | 脚本已自动补丁 |

**对比摘要**（详见 `Documents/_models_diff_report.txt`）：

- 库中已删除、代码曾保留：**17** 张表
- 库中新增：**8** 张表
- 标量字段变更：**43** 处
- 结构差异实体：**17** 个

当前全量编译：**267 个错误**（Models 层 0 错误，业务层待适配）。

---

## 2. 架构变化总览

```mermaid
flowchart TB
    subgraph old [旧质量模型]
        InspItem --> SipInspItem
        InspDefect --> InspOrderDefect
        InspOrder --> InspOrderItem
        InspOrder --> InspOrderPropItem
        InspOrder --> InspOrderToWo
        Aql --> AqlStandard
        SamplingPlan --> SamplingPlanByDefect
    end

    subgraph new [新质量模型]
        Defect --> ControlPlanDefect
        ControlPlan --> ControlPlanItem
        ControlPlanItem --> ControlPlanDefect
        Sip --> SipInspItem
        SipInspItem --> InspOrderDetail
        InspOrder --> InspOrderDetail
        SamplingPlan --> SamplingPlanDetail
    end

    subgraph prod [生产/仓储]
        WorkOrderType表 --> WorkOrderType枚举字段
        WorkCpltOrderTransRcd --> 删除
        WorkCpltOrder --> 新增审核字段
        ProdCpltOrder --> 新增成品完工单
        StorageCol/Row --> StorageCell四向索引
    end
```

---

## 3. 表级映射

### 3.1 已删除表 → 替代方案

| 删除实体 | 替代 / 说明 |
|---|---|
| `InspDefect` | → `Defect`（全局缺陷主数据） |
| `InspItem` | → 字段内嵌至 `SipInspItem`（不再 FK 独立检验项） |
| `InspItemDefect` | → `ControlPlanDefect`（CP 项 ↔ 缺陷 + 严重度） |
| `InspOrderItem` | → `InspOrderDetail`（关联 `SipInspItemId`） |
| `InspOrderDefect` | **库中无对应表**；缺陷记录需在新流程中重新设计（或仅存于明细/外部系统） |
| `InspOrderPropItem` | **库中无对应表**；扩展属性若仍需要，需确认是否迁移到其他表 |
| `InspOrderToWo` | **库中无对应表**；检验单改由 `SourceType` + `SourceId` 泛化溯源 |
| `Aql` / `AqlStandard` | → `SamplingPlanDetail.AqlValue` + `AcceptPoint` / `RejectPoint` |
| `SamplingPlanByDefect` | → `SamplingPlanDetail`（按批量区间 + 检验等级） |
| `SamplingPlanTransRcd` | **库中无**；状态流转可仿 `ControlPlanTransRcd` / `SipTransRcd` 模式或暂不实现 |
| `SipProp` / `SipToolingAsgmt` | **库中无**；SIP 扩展属性/工装关联 API 需删除或改设计 |
| `StorageCol` / `StorageRow` | **库中无**；库位改为 `StorageCell` 四向索引 |
| `WorkOrderType`（表） | → `WorkOrder.WorkOrderType`（int 枚举字段） |
| `WorkCpltOrderTransRcd` | **库中无**；工序完工单状态机改由 `CreatedBy/At`、`ReviewedBy/At` 表达 |

### 3.2 新增表

| 实体 | 职责 |
|---|---|
| `ControlPlan` | 产品级控制计划（类型/状态/版本） |
| `ControlPlanItem` | CP 检验项（阶段、Routing/Operation、抽样、AQL、反应计划） |
| `ControlPlanDefect` | CP 项关联缺陷及 `DefectSeverity` |
| `ControlPlanTransRcd` | CP 状态流转记录 |
| `Defect` | 缺陷主数据（Code/Name） |
| `InspOrderDetail` | 检验单明细（样品序号、SN、检验值、结果） |
| `ProdCpltOrder` | 成品完工单（按 `MfgOrder` + 成品 `StorageZone`） |
| `SamplingPlanDetail` | 抽样方案明细（批量区间、样本量、AQL、Ac/Re） |

### 3.3 重要字段变更

**InspOrder**

| 新增 | 说明 |
|---|---|
| `SourceType` | 来源类型（工单/采购/其它，字符串） |
| `SourceId` | 来源主键 |
| `ControlPlanStage` | IQC / IPQC / FQC / OQC |
| `BatchNo` | 产品批次 |

**Sip / SipInspItem**

- 删除 `SipCode`；新增 `SamplingType`、`SampleSize`、`InspLevel`、`AqlValue`
- `SipInspItem` 内嵌原 `InspItem` 全部检验项字段（`InspItemType/Name`、`ValueType`、`Specification` 等）

**SamplingPlan**

- 头表仅保留 `SamplingPlanNo`、`SamplingPlanStatus`、`Memo`
- 抽样规则全部下沉至 `SamplingPlanDetail`

**WorkOrder**

- `WorkOrderTypeId` → `WorkOrderType`（int，对应 `SystemDictionary.WorkOrderType` 枚举）
- 新增 `LinkedWorkOrderId`（关联工单）

**WorkCpltOrder**

- 删除 `WorkCpltOrderStatus`
- 新增 `CreatedBy`、`CreatedAt`、`ReviewedBy`、`ReviewedAt`（与 `ProdCpltOrder` 审核模式一致）

**StorageCell**

- `StorageRowIndexBegin/End`、`StorageColIndexBegin/End`  
  → `StorageTopIndex`、`StorageLeftIndex`、`StorageRightIndex`、`StorageBottomIndex`

**StorageUnit**

- 删除 `StorageUnitCode`

---

## 4. 业务层修改方案（P1）

编译错误按文件分布：

| 文件 | 错误数 | 优先级 |
|---|---|---|
| `QualityMgmtService.cs` | ~272 | P1-A |
| `FactoryModelService.cs` | ~128 | P1-C |
| `OrderMgmtService.cs` | ~120 | P1-B |
| `MaterialControlService.cs` | ~12 | P1-D |
| `ApsService.cs` | ~2 | P1-B |

### P1-A 质量管理（`QualityMgmtService` + DTO + Controller）

#### 4.1 缺陷主数据：`InspDefect` → `Defect`

| 动作 | 文件 |
|---|---|
| 重命名 DTO | `InspDefectDto` → `DefectDto`（字段：`DefectId/Code/Name/Memo`） |
| 重写 CRUD | `Create/Update/Delete/GetInspDefect*` → `*Defect*` |
| 删除枚举 API | `GetInspDefectSeverityList`、`GetInspDefectCategoryList`（`Defect` 表无对应字段；严重度在 `ControlPlanDefect.DefectSeverity`） |
| 接口 | `IQualityMgmtService`、`QualityMgmtController` 同步 |

#### 4.2 检验项：`InspItem` → 删除独立 CRUD

- **删除** `InspItemDto`、`InspItemDefectDto` 及全部 `Create/Update/Delete/GetInspItem*` 方法
- 检验项维护并入 **SIP 子表** `SipInspItem`（见 4.3）
- 保留枚举 `GetInspItemTypeList`、`GetInspValueTypeList`（仍用于 `SipInspItem`）

#### 4.3 SIP 重构

**`SipDto` / `SipInspItemDto` 字段对齐新 Model：**

```
Sip: 删 SipCode；增 SamplingType, SampleSize, InspLevel, AqlValue, SamplingInterval
SipInspItem: 删 InspItemId；增 InspItemType, InspItemName, ValueType, ValuePrecision,
             ValueDefault, Specification, MeasurementDevice, InspMethodDesc,
             NominalValue, LslValue, UslValue, AqlValue, AcceptPoint, RejectPoint, IsSpcItem
```

**删除：**

- `SipPropDto`、`SipInspDefectDto` 及相关 Service/Controller 端点
- `GetSamplingMethodList`、`GetSamplingIntervalTypeList` → 改为 `GetSamplingTypeList`（与 CP/SIP 统一）

**Service 逻辑：**

- 创建/更新 SIP 时直接读写 `SipInspItem` 内嵌字段，不再 `Include(x => x.InspItem)`
- 发布/审核流程仍用 `SipTransRcd`

#### 4.4 抽样方案：`SamplingPlan` + `SamplingPlanDetail`

- `SamplingPlanDto` 删除头表上的 `InspLevel`、`SamplingSize`、`SamplingInterval*` 等
- 新增 `SamplingPlanDetailDto` 列表（子表 CRUD 或随头表聚合保存）
- 删除所有 `SamplingPlanByDefect`、`SamplingPlanTransRcd` 引用

#### 4.5 检验单：`InspOrder` + `InspOrderDetail`

**`InspOrderDto` 变更：**

```
增: SourceType, SourceId, ControlPlanStage, BatchNo
删: InspOrderItem, InspOrderDefect, InspOrderPropItem, InspOrderToWo 子集合
增: InspOrderDetail 子集合
```

**`InspOrderDetailDto`（新建）：**

```
InspOrderDetailId, InspOrderId, InspSn, InventorySn,
SipInspItemId, InspItemValue, InspResult
```

**Service 重写要点：**

- `CreateInspOrder`：按 SIP 展开 `SipInspItem` 生成 `InspOrderDetail` 行
- `SaveInspOrder`：更新明细检验值/结果，汇总 `QualifiedQty`
- 删除与 `InspOrderDefect`、`InspOrderToWo` 相关的全部逻辑
- `Start/Submit/Review/Close`：保留状态机，改用 `InspOrderTransRcd`

#### 4.6 控制计划（全新模块）

新增 DTO / Service / Controller（建议独立 `#region` 或拆 `ControlPlanService`）：

| API 建议 | 实体 |
|---|---|
| CP 头 CRUD + 发布/废止 | `ControlPlan` + `ControlPlanTransRcd` |
| CP 项 CRUD（含 Routing/Operation 校验） | `ControlPlanItem` |
| CP 缺陷关联 CRUD | `ControlPlanDefect` + `Defect` |
| 枚举 | `ControlPlanType`、`ControlPlanStatus`、`ControlPlanStage`、`CharacteristicType`、`SamplingType` |

**与 SIP 关系：** CP 定义“检什么、在哪检”；SIP 为可执行的检验规程模板；`InspOrder` 通过 `SipId` + `ControlPlanStage` 落地。

#### 4.7 待删除 DTO 文件

```
InspDefectDto.cs      → 改为 DefectDto.cs
InspItemDto.cs
InspItemDefectDto.cs
InspOrderItemDto.cs
InspOrderDefectDto.cs
InspOrderPropItemDto.cs
SipPropDto.cs
SipInspDefectDto.cs
QcInspDefectItemDto.cs   （若仅服务旧结构）
QcOrderDetailDto.cs      （评估后改或删）
```

---

### P1-B 生产订单（`OrderMgmtService` + DTO）

#### 4.8 `WorkOrder`

```csharp
// 旧
WorkOrderTypeId = dto.WorkOrderTypeId;
// 新
WorkOrderType = dto.WorkOrderType;
LinkedWorkOrderId = dto.LinkedWorkOrderId;  // DTO 需新增
```

- **删除** `WorkOrderType` 表 CRUD（`GetWorkOrderTypeList` 等）→ 改为 `SystemDictionary.WorkOrderType` 枚举 API（可放 `IMasterDataService`）
- 更新 `WorkOrderDto`

#### 4.9 `WorkCpltOrder`（工序完工）

- 删除所有 `WorkCpltOrderStatus` 状态机及 `WorkCpltOrderTransRcd` 写入
- 改用 `CreatedBy/At`、`ReviewedBy/At` 表达创建与审核
- 保留 `Qty`、`BadQty`、`WorkCenterId` 等业务字段
- 若前端仍要“状态”，用计算属性推导（例如：`ReviewedAt != null` → 已审核）

#### 4.10 `ProdCpltOrder`（成品完工，新增）

- 新增 `ProdCpltOrderDto` + CRUD + 审核 API
- 关联：`MfgOrderId`、`ProductId`、`AreaId`、`StorageZoneId`
- 与 `WorkCpltOrder`（工序级）职责分离，勿混用

#### 4.11 `ApsService`（~2 处）

- 检索 `WorkOrderTypeId` → 改为 `WorkOrderType`

---

### P1-C 工厂模型 / 仓储（`FactoryModelService`）

#### 4.12 删除 Row/Col 维度

**删除 API 与实现：**

- `StorageRow` / `StorageCol` 全部 CRUD
- `StorageRowDto` / `StorageColDto`

**`StorageCell` 重写：**

```csharp
// 旧
StorageRowIndexBegin, StorageRowIndexEnd, StorageColIndexBegin, StorageColIndexEnd
// 新
StorageTopIndex, StorageLeftIndex, StorageRightIndex, StorageBottomIndex
```

**`StorageUnit`：**

- 删除 `StorageUnitCode` 字段及校验
- 列表/详情不再 `Include(StorageRow)`、`Include(StorageCol)`

**`StorageCellDto` / `StorageUnitDto`：** 字段与上表对齐。

---

### P1-D 物料控制（`MaterialControlService`，~12 处）

- 检查是否引用 `StorageCol`/`StorageRow`/`StorageUnitCode`
- 按 P1-C 同样规则替换为 `StorageCell` 四向索引

---

## 5. 枚举与字典（P2）

在 `Scutum.Core/SystemDictionary.cs` 补充（与 DB 注释一致）：

| 枚举 | 用途 |
|---|---|
| `ControlPlanType` | 样件 / 试生产 / 量产 CP |
| `ControlPlanStatus` | Design / Review / Release / Obsolete |
| `ControlPlanStage` | IQC / IPQC / FQC / OQC |
| `CharacteristicType` | Product / Process |
| `SamplingType` | None / ByLot / ByTime / AQL |
| `DefectSeverity` | 致命 / 主要 / 次要（用于 `ControlPlanDefect`） |
| `InspResult` | 未检 / 合格 / 不合格（`InspOrderDetail`） |

**保留但调整引用：**

- `WorkOrderType`：从表驱动改为纯枚举（删除 `WorkOrderTypeDto`）
- `InspItemType`、`InspValueType`：继续用于 `SipInspItem`

**可删除或标记废弃：**

- `InspDefectSeverity`、`InspDefectCategory`（若无其它引用）
- `WorkCpltOrderStatus`（库中已删）
- `SipSamplingMethod`、`SamplingIntervalType`（合并为 `SamplingType`）

---

## 6. API 变更清单（前端联调）

| 变更类型 | 端点/模块 |
|---|---|
| **删除** | `/InspDefect` → 改为 `/Defect` |
| **删除** | `/InspItem` 全套 |
| **删除** | `/SipProp`、`/SipToolingAsgmt` |
| **删除** | `/WorkOrderType` 表维护 |
| **删除** | `/StorageRow`、`/StorageCol` |
| **修改** | `/Sip`、`/SipInspItem` 字段 |
| **修改** | `/SamplingPlan` + 新增 `/SamplingPlanDetail` |
| **修改** | `/InspOrder` 子结构 → `InspOrderDetail` |
| **修改** | `/WorkOrder`（`WorkOrderType`、 `LinkedWorkOrderId`） |
| **修改** | `/WorkCpltOrder`（去状态枚举，加审核字段） |
| **新增** | `/ControlPlan`、`/ControlPlanItem`、`/ControlPlanDefect` |
| **新增** | `/ProdCpltOrder` |
| **新增** | 枚举：`ControlPlan*`、`SamplingType`、`DefectSeverity` |

---

## 7. 建议实施顺序

```
Phase 1  Enum + DTO 骨架（不删旧 API，先加新 DTO）
Phase 2  Defect + SamplingPlanDetail + StorageCell（错误较少的域）
Phase 3  WorkOrder + WorkCpltOrder + ProdCpltOrder
Phase 4  Sip + SipInspItem 聚合 CRUD
Phase 5  InspOrder + InspOrderDetail 全流程
Phase 6  ControlPlan 全新模块
Phase 7  删除废弃 DTO/端点，更新 Documents/质量管理数据库设计.md
```

每 Phase 结束执行 `dotnet build` 直至 0 错误。

---

## 8. 验证清单

- [ ] `Scutum.Data.Models` 194 文件，无手工残留旧实体
- [ ] `dotnet build Scutum2.DECA.Backend.sln` 0 错误
- [ ] 质量管理：Defect / SIP / SamplingPlan / InspOrder / ControlPlan 联调
- [ ] 生产：WorkOrder 类型枚举、工序完工审核、成品完工单
- [ ] 仓储：StorageCell 四向索引创建与库存落位
- [ ] 前端：按第 6 节 API 变更清单回归

---

## 9. 附录

### 9.1 重新生成 Models

```powershell
powershell -ExecutionPolicy Bypass -File .\_scaffold_models.ps1
```

### 9.2 临时目录（迁移完成后可删）

- `_scaffold_fresh/` — 上次对比用 scaffold 输出
- `_models_compare_current/` — 迁移前 Models 备份

### 9.3 相关文档

- `Documents/_models_diff_report.txt` — 机器可读 diff
- `Documents/质量管理数据库设计.md` — 业务设计（Phase 7 需与实现对齐）

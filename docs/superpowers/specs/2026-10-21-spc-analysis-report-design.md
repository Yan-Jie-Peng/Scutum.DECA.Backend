# SPC 分析报表设计

**日期**：2026-10-21  
**状态**：待用户审阅  
**关联**：`Documents/SPC.md`、截图「SPC 分析报表」布局

## 1. 目标

在质量管理「统计过程分析」入口提供一页式 SPC 分析报表：筛选条件 + 顶栏指标 + 左侧控制图 + 右侧直方图与过程能力指数；数据来自首件检/巡检已判定或已审核检验单。

## 2. 已确认决策

| 项 | 决策 |
|----|------|
| 页面形态 | 改造 `StatisticalProcessAnalysis.vue` 为一页整合布局（对齐截图） |
| 控制图 | 界面名称「X̄-R」；算法为 **I-MR（单值-移动极差）** |
| 产线 | 首期不做产线筛选，不展示产线控件 |
| SIP 项目 | 产品 + 检验类型 → `SipStatus=Release` 中最新版本 SIP 的**全部数值型**项目（不限 `IsSpcItem`） |
| 规格 / 控制限 | USL/LSL 取 SIP 项目；UCL/CL/LCL 按当前样本 I-MR 实时计算 |
| 合格判定 | 仅按规格内外；不因超控制限计不合格 |
| 能力评价 | 只展示 Cp/Cpk/Pp/Ppk 数值，无「良好」等文字档位 |
| 权限 / 路由 | `/StatisticalProcessAnalysis`，`QCM.StatisticalProcessAnalysis.*` |
| 导出 | 支持导出报表区域 PNG；首期不做 Excel |
| 检验单状态 | `InspOrderStatus` ∈ {已判定 110, 已审核 200} |
| 架构 | 后端统一计算；前端筛选、渲染、导出 |

## 3. 架构

```
[StatisticalProcessAnalysis.vue]
  → GetSpcSipInspItems（项目下拉）
  → GetSpcAnalysisReport（主报表）
       ↓
QualityMgmtController → QualityMgmtService
       ↓
InspOrder / InspOrderDetail / Sip / SipInspItem / Area / Inventory
```

- 后端：`QualityMgmtController` + `QualityMgmtService`（或抽取纯计算 helper，仍由该服务编排）。
- 前端：替换现有 `StatisticalProcessAnalysis.vue` 内容；ECharts 绘图；导出可用 html2canvas 或等价方案截取报表主区域。
- 既有 `/SpcControlChart`、`/ProcessCapability` 首期不动。

## 4. 接口

### 4.1 `GetSpcSipInspItems`

**入参**：`inventoryId`，`inspType`（首件 1000 / 巡检 1100）

**逻辑**：

1. 查 `Sip`：`InventoryId` + `InspType` + `SipStatus = Release(300)`。
2. 「最新」：与现有服务一致，按 `ParseSipVersionKey(SipVersion)` 降序取第一条；同版本再按 `SipId` 降序。
3. 返回该 SIP 下 `ValueType = Numeric(2000)` 的 `SipInspItem` 列表（含 Id、名称、USL/LSL、单位等展示字段）。

### 4.2 `GetSpcAnalysisReport`

**入参**：

| 字段 | 必填 | 说明 |
|------|------|------|
| startDate / endDate | 是 | 默认前端：结束=今天，开始=结束−30 天 |
| areaId | 否 | 空=全部车间 |
| inventoryId | 是 | 产品 |
| inspType | 是 | 首件或巡检 |
| sipInspItemId | 是 | 检验项目 |

**出参**：

- `summary`：`totalCount`，`qualifiedCount`，`unqualifiedCount`，`defectRate`，`lsl`，`usl`，规格范围展示文案
- `xBarChart`（单值图）：`points[]`（序号、inspOrderId、x、时间），`ucl`，`cl`，`lcl`
- `rChart`（MR 图）：`points[]`（移动极差），`ucl`，`cl`，`lcl`
- `histogram`：`bins[]`，`normalCurve[]`，`lsl`，`usl`
- `capability`：`cp`，`cpk`，`pp`，`ppk`（不可算时为 null）
- `meta`：sipId，sipVersion，itemName，unit 等

统一包装为现有 `ExecResult<T>`。

## 5. 取样与过滤

1. 检验单：`ControlPlanStage` / 类型与现有首件、巡检列表一致（IPQC + 对应 `InspType`）。
2. `OrderStatus ∈ {110, 200}`。
3. 日期落在 `[startDate, endDate]`（按与良率分析相同的时间字段约定，优先判定/审核完成时间，实现时与 `YieldAnalysis` 对齐）。
4. 车间：与现有首件/巡检 Area 解析一致；`areaId` 有值则过滤。
5. `InventoryId` 匹配；明细 `SipInspItemId` 匹配。
6. `InspItemValue` 可解析为 `decimal`；不可解析的明细跳过；整单无有效测值则该单不产生样本点。
7. **样本点** = 该检验单内该项目所有有效测值的算术平均。
8. 排序：检验时间升序，同秒按 `InspOrderId`。

## 6. 算法（I-MR）

样本 \(x_1 \ldots x_n\)：

- \(\bar{x} = \mathrm{CL}_X\)
- \(MR_i = |x_i - x_{i-1}|\)（\(i \ge 2\)），\(\overline{MR} = \mathrm{CL}_{MR}\)
- \(\mathrm{UCL}_X = \bar{x} + 2.66\,\overline{MR}\)，\(\mathrm{LCL}_X = \bar{x} - 2.66\,\overline{MR}\)
- \(\mathrm{UCL}_{MR} = 3.267\,\overline{MR}\)，\(\mathrm{LCL}_{MR} = 0\)
- \(n < 2\)：可返回点列；控制限与能力指数为 null

**合格**：\(x_i\) 落在规格内（单侧规格只判存在的一侧）；不良率 = 不合格数 / n。

**能力**：

- \(\hat\sigma_{within} = \overline{MR}/1.128\)
- \(\hat\sigma_{overall}\) = 样本标准差（除以 \(n-1\)）
- \(Cp = (USL-LSL)/(6\hat\sigma_{within})\)
- \(Cpk = \min(USL-\bar{x},\bar{x}-LSL)/(3\hat\sigma_{within})\)
- \(Pp/Ppk\) 用 \(\hat\sigma_{overall}\)
- 缺规格、\(\sigma=0\) 或 \(n<2\) → 对应指数 null，前端显示「—」

**直方图**：全部 \(x_i\) 分箱；正态曲线用 \(\bar{x}\) 与 \(\hat\sigma_{overall}\)；竖线 LSL/USL。

## 7. 前端交互

- 筛选：日期、车间、产品、类型、项目；无产线。
- 产品/类型变更 → 清空项目并重拉项目列表。
- 产品、类型、项目齐全后点「查询」才拉主报表；进入页不自动查完整报表。
- 无数据：提示「暂无数据」，图表与指标清空或 0 / —。
- 导出：无数据时禁用或提示；有数据时导出指标+图+表区域为 PNG。

## 8. 非目标（首期不做）

- 产线筛选
- Excel 导出
- 能力指数文字评价
- 控制限手工配置
- 替换或下线 `SpcControlChart` / `ProcessCapability`
- Western Electric / Nelson 判异规则高亮（未要求则不做）

## 9. 测试要点

- 多测值单：样本点等于明细均值。
- 状态 110 与 200 均计入；Wait/Create 不计。
- 仅 Release 最新 SIP 的数值项出现在下拉。
- n=0、n=1、无规格、半边规格、全非数字测值。
- 规格外点计入不合格，仅超控制限不计入不合格。
- 权限码与路由不变时可访问。

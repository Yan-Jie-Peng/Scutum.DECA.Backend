# Indicator 时间维度与适用 Area 配置设计

**日期**：2026-12-07  
**状态**：已批准并实现中  
**关联**：`Indicator` / `IndicatorDef` / `IndicatorCube`、`AggIndicatorCubeTask`、`IndicatorDef.vue`

## 1. 目标

为 KPI 指标主数据 `Indicator` 增加两套可管理范围，并在 Cube 聚合时生效：

1. **时间维度范围**：指定该指标需要在哪些时间粒度上聚合（年 / 月 / 周 / 日 / 班次）。
2. **适用 Area**：指定该指标适用于哪些 Area；WorkCenter / Area / Site 三层写入均受此约束。

前端不新开菜单，在现有「指标定义」(`IndicatorDef`) 新增/编辑弹窗中维护（配置挂在父级 `Indicator`，同指标各 Def 版本共用）。

## 2. 已确认决策

| 项 | 决策 |
|----|------|
| 配置挂载层 | `Indicator`（非 `IndicatorDef`） |
| 前端入口 | 扩展 `IndicatorDef.vue` 编辑弹窗（不新建独立「指标管理」页） |
| 库表形态 | 两张关联表：`IndicatorTimeGranularity`、`IndicatorArea` |
| 空配置语义 | 无关联行 = 不参与聚合；时间维空或 Area 空任一成立则整指标跳过 |
| 保存校验 | 前端/后端均不强制至少勾选 1 项；允许全不选 |
| Area 对空间粒度 | WorkCenter / Area / Site 三层均按适用 Area 过滤 |
| Site 汇总口径 | 仅汇总已选 Area 下的事实，不含同厂未选 Area |
| 现网兼容迁移 | 上线脚本为已有 Indicator 插入全部时间粒度 + 全部 Area |
| 新建指标默认 | 两套关联皆空，直至在 Def 弹窗勾选 |
| 权限 | 沿用 `PRF.IndicatorDef.*`，不新增菜单码 |

## 3. 架构

```
[IndicatorDef.vue 弹窗]
  TimeGranularities / AreaIds  （属 Indicator）
  + IndicatorDef 公式字段
       ↓
PerfAnalysisController
  Create/Update IndicatorDef（同事务写关联表）
       ↓
Indicator
  ├── IndicatorTimeGranularity[]
  ├── IndicatorArea[]
  └── IndicatorDef[]
       ↓
AggregateIndicatorCube / AggIndicatorCubeTask
  按 T∩启用时间维、A 过滤空间维后写入 IndicatorCube
```

## 4. 数据库

### 4.1 `IndicatorTimeGranularity`

| 列 | 类型 | 说明 |
|----|------|------|
| `Id` | int, PK, sequence | 主键 |
| `IndicatorId` | int, NOT NULL, FK → `Indicator` | 指标 |
| `TimeGranularity` | int, NOT NULL | `TimeGranularity` 枚举：Year=10, Month=20, Week=30, Day=40, WorkShift=50 |

- 唯一索引：`(IndicatorId, TimeGranularity)`
- 索引：`IndicatorId`
- 删除 Indicator：级联删除本表行（删除 Indicator 本身仍受现有「有 Def/Cube 则禁止」约束）

### 4.2 `IndicatorArea`

| 列 | 类型 | 说明 |
|----|------|------|
| `Id` | int, PK, sequence | 主键 |
| `IndicatorId` | int, NOT NULL, FK → `Indicator` | 指标 |
| `AreaId` | int, NOT NULL, FK → `Area` | 适用区域 |

- 唯一索引：`(IndicatorId, AreaId)`
- 索引：`IndicatorId`、`AreaId`
- FK：与项目现有关联表风格一致（参考 `DeptArea`）

### 4.3 不改动

- `Indicator`、`IndicatorDef`、`IndicatorCube` 表结构不变。
- Cube 仍使用现有 `TimeGranularity`、`DimArea` 等字段；仅写入前增加启用过滤。

### 4.4 迁移

1. 建表 + EF 实体 / `ScutumContext` 配置。
2. 数据脚本：对每个已有 `IndicatorId`：
   - 插入 5 条时间维（10/20/30/40/50）；
   - 对当前 `Area` 表每一行插入一条 `IndicatorArea`。
3. 迁移后行为与现网「全时间维 × 全 Area」一致；之后由界面收窄。

## 5. 后端

### 5.1 DTO

扩展 `IndicatorDto`：

- `List<int> TimeGranularities`
- `List<int> AreaIds`
- 列表可选摘要：`TimeGranularityNames`、`AreaCount` / `AreaNames`

`IndicatorDefDto` 同样带上上述字段（或嵌套），供弹窗一次回填；列表可带摘要列数据。

`GetIndicatorByID` / `GetIndicatorList` / `GetIndicatorDefByID` / `GetIndicatorDefList` 按需填充。

### 5.2 保存

在 `CreateIndicatorDef` / `UpdateIndicatorDef` 请求中接收 `TimeGranularities`、`AreaIds`：

1. 校验 Indicator 存在、Def 原有校验不变。
2. **不**校验列表非空；前端每次保存须显式提交两个数组（可为 `[]`），后端以提交值为准全量替换，避免「字段缺失被当成不清空」。
3. `TimeGranularities` / `AreaIds` 中非法枚举或不存在的 AreaId：拒绝并回滚（与现有 Enum / 外键校验风格一致）。
4. 同事务内按 `IndicatorId` 对两张关联表 **先删后插**（空列表 = 清空）。
5. 再写入/更新 `IndicatorDef`。

不强制新增独立 `SaveIndicatorScope` 接口；若后续有独立主数据页可再抽。

删除 Indicator：现有规则不变；成功删除时级联清理关联行。

### 5.3 `AggregateIndicatorCube`

对每个当前生效的 Def（及其 `IndicatorId`）：

1. 加载该指标的时间维集合 `T`、Area 集合 `A`。
2. 若 `T` 为空 **或** `A` 为空 → **跳过该指标**（不写 Cube）。
3. 时间循环：仅处理全局候选粒度与 `T` 的交集（仍尊重任务窗口是否包含 Year 等现有逻辑）。
4. 空间过滤：
   - **WorkCenter**：仅 `DimArea ∈ A` 的分组写入。
   - **Area**：仅 `DimArea ∈ A`。
   - **Site**：构建分组/度量时只纳入属于 `A` 的 Area 事实，再汇总到 Site（非整站未选 Area）。
5. 旧 Cube 删除逻辑保持按指标 + 时间窗；本轮未启用的粒度不再写入。首期不强制清理历史残留粗粒度行；若需要可后续加一次性清理或全量 Rebuild。

## 6. 前端（`IndicatorDef.vue`）

### 6.1 编辑弹窗

在「指标 / 版本」相关区域增加两块（提示文案：同指标各公式版本共用）：

1. **时间维度**：`el-checkbox-group`，选项来自 `GetTimeGranularityList`；允许全不选。
2. **适用 Area**：可筛选多选 `el-select`（Area 很多时可再改为穿梭框）；展示 `AreaCode - AreaName`；允许全不选。

行为：

- 选择/切换 `IndicatorId` 时加载该指标已有配置。
- 保存时与 Def 一并提交 `TimeGranularities`、`AreaIds`。
- 只读模式控件 disabled。

### 6.2 列表

`indicatorDef.js` 增加可选摘要列：

- 时间维度：如 `日,班次`
- 适用区域：如 `3 个区域`（tooltip 列名称）

### 6.3 不做

- 不新建 `/Indicator` 路由与独立主数据页。
- 不改 `IndicatorCube.vue` 布局。

## 7. 错误处理与边界

| 场景 | 行为 |
|------|------|
| 新建指标从未勾选范围 | 关联表为空，Cube 任务跳过 |
| 保存时清空全部勾选 | 清空关联行，之后不再聚合 |
| Area 主数据被删 | 依赖 FK/业务校验；管理端保存时以当前勾选为准重写 |
| 非法 TimeGranularity / 不存在的 AreaId | 拒绝整次保存并回滚 |
| 迁移未跑 | 所有指标空配置 → Cube 全空；上线必须先跑迁移 |

## 8. 测试要点

- 迁移后：未改配置的指标仍产出全时间维 × 相关空间维结果（与改前可比）。
- 只勾日+班次：不出现周/月/年 Cube 行。
- 只勾部分 Area：WorkCenter/Area 仅这些 Area；Site 值等于这些 Area 事实汇总，不含未选 Area。
- 时间维或 Area 全不选：该指标无新 Cube 行。
- 同 Indicator 两条 Def：改范围后两条编辑回填一致。
- Def 校验失败时关联表不部分提交（同事务回滚）。
- 提交非法时间维或无效 AreaId 时整单失败。

## 9. 范围外

- 独立 Indicator 主数据管理页。
- 按空间粒度（Site/WorkCenter）单独配置启用（仅 Area 白名单）。
- Cube 历史脏数据自动清理任务（可选后续）。
- 按 IndicatorDef 版本分叉范围配置。
}
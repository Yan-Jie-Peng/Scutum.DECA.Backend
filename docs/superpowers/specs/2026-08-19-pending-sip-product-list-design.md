# 待维护 SIP 产品查询接口设计

日期：2026-08-19  
模块：质量管理（QualityMgmt）  
状态：已实现

## 1. 背景与目标

帮助质量管理人员掌握当前区域需要维护的 SIP。前端按区域与 SIP 类型查询：哪些产品尚未创建对应 SIP，哪些已创建但最新版本尚未发布，以便创建或快捷发布。

## 2. 接口约定

- 方法：`POST`
- 路径：`/api/QualityMgmt/GetPendingSipProductList`
- 归属：`QualityMgmtController` → `IQualityMgmtService` / `QualityMgmtService`

### 2.1 入参

| 字段 | 类型 | 说明 |
|---|---|---|
| SipType | int | 规程类型（SipType） |
| InspType | int | 检验类型（InspType） |
| AreaId | int | 区域 ID |
| ReturnType | int | `0`：仅返回未创建 SIP 的产品；`1`：仅返回已创建但最新版未发布（设计/审核）的产品 |

### 2.2 出参

`ExecResult<List<PendingSipProductDto>>`，每条：

| 字段 | 类型 | 说明 |
|---|---|---|
| ProductId | int | 产品（存货）ID |
| ProductCode | string | 产品编码 |
| ProductName | string | 产品名称 |
| SipId | int | 最新未发布 SIP 的 ID；`ReturnType=0` 时为 `0` |
| SipVersion | string | SIP 版本；`ReturnType=0` 时为空 |
| SipStatus | int | SIP 状态；`ReturnType=0` 时为 `0` |

不做分页。发布仍走现有 `ReleaseSip`。

## 3. 查询规则

### 3.1 取区域未关闭工单产品

1. 工单条件：`WorkOrderStatus != Closed`（含创建、下达、进行、挂起、完工）。
2. 有效区域解析（优先工作中心）：
   - 若存在当前有效工作中心分配（`WorkOrderCenterAsgmt.RcdStatus = Active`）：取 `RcdTimestamp` 最新一条对应的 `WorkCenter.AreaId`。
   - 否则：取所属 `MfgOrder.AreaId`。
3. 保留有效区域等于入参 `AreaId` 的工单，对其 `ProductId` 去重。

### 3.2 判定 SIP（忽略废止）

对每个产品，查询同时满足：

- `InventoryId` = 产品 ID
- `SipType`、`InspType` 与入参一致
- `SipStatus != Obsolete`（已废止一律忽略）

在剩余记录中取最新版本：

1. 按 `SipVersion` 解析键降序（`major.minor`，与工艺路线 `ParseRoutingVersionKey` 相同算法）
2. 再按 `SipId` 降序

### 3.3 按 ReturnType 过滤

| ReturnType | 条件 | 返回字段 |
|---|---|---|
| 0 | 无任何有效（非废止）SIP | `SipId=0`，`SipVersion` 空，`SipStatus=0` |
| 1 | 最新版状态为 `Design` 或 `Review` | 填入该最新版的 `SipId` / `SipVersion` / `SipStatus` |

说明：

- 最新版已是 `Release`：不返回（两种 ReturnType 都不返回）。
- 仅有已废止 SIP：视为未创建；仅 `ReturnType=0` 返回。
- 已发布旧版 + 未发布新版：按最新版算未发布；`ReturnType=1` 返回新版 `SipId`。

## 4. 边界与异常

| 场景 | 处理 |
|---|---|
| AreaId 不存在 | 业务异常：区域不存在 |
| ReturnType 非 0/1 | 业务异常：返回类型无效 |
| SipType / InspType ≤ 0 | 业务异常：要求合法枚举值 |
| 无未关闭工单 / 无待维护产品 | 返回空列表 |
| 同一产品多张未关闭工单 | 产品只出现一次 |
| 多个有效工作中心分配 | 取 `RcdTimestamp` 最新 |
| SipVersion 无法解析 | 版本键视为 0，靠 SipId 比较 |

## 5. 实现范围

新增：

- 请求 DTO、结果 DTO（放在 `Scutum.Data.Dtos`，可与 Sip 相关 DTO 同文件或独立文件）
- `IQualityMgmtService.GetPendingSipProductList`
- `QualityMgmtService` 实现（含私有版本解析方法，不改动工艺模块）
- `QualityMgmtController` 对应 Action

不改动：

- 现有 SIP 创建 / 审核 / 发布 / 废止流程
- 工艺路线导入逻辑（仅复用版本比较算法思路）

## 6. 验证建议

- `ReturnType=0`：无 SIP 产品出现；仅有废止 SIP 的产品出现；已有发布最新版的产品不出现。
- `ReturnType=1`：设计/审核最新版出现且 `SipId` 正确；已发布最新版不出现；旧版发布 + 新版设计时返回新版。
- 区域：有工作中心分配时以工作中心区域为准；无分配时回退制造订单区域。
- 工单：关闭工单不参与；完工未关闭工单参与。

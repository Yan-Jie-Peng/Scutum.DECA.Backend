# Web 完工入库单标签打印（DevExpress PDF）

日期：2026-09-04  
范围：Backend（服务端渲染）+ Web（成品管理 · 完工视图）  
关联：`2026-09-04-prodcpltorder-print-template-type-design.md`（HMI 已注册 `ProdCpltOrder` 模板类型）

## 目标

在成品管理「完工视图」列表中，为**已审核入库**的完工单提供「打印」：选择 `DataSourceName=ProdCpltOrder` 的 DevExpress 模板，由 Backend 渲染 PDF，在弹框预览后通过**浏览器打印界面**选打印机并出纸。

## 非目标

- Web 端模板设计器
- 自定义字段（TemplateCustomField）输入与绑定填值
- 打印张数选择（固定 1 张）
- QZ Tray / 本地打印桥 / 弹框内打印机列表
- 批量多单打印
- 改造 HMI 现有打印页

## 约定

| 项 | 值 |
|----|-----|
| 入口 | `ProdCpltOrderListView.vue` 操作列 |
| 可见条件 | `!!row.ReviewedBy`（已审核入库） |
| 功能名 | 打印（`UI.打印`） |
| 数据源过滤 | `DataSourceName = ProdCpltOrder` |
| 模板仅 1 个时 | 自动选中并立即请求 PDF |
| 标签张数 | 固定 `labelCount = 1` |
| 自定义字段 | 本期不处理（列留空） |
| 打印机选择 | 浏览器系统打印对话框 |
| 打印历史 | 调用浏览器 `print()` **成功发起后**再写；预览不写 |
| OrderType | `1011`（`OrderType.ProdCpltOrder`） |

## 架构与数据流

```
完工视图列表（已审核）
    │ 点击「打印」
    ▼
打印弹框
    ├─ GetPrintTemplateList（DataSourceName=ProdCpltOrder）
    ├─ 0 个 → 提示无模板
    ├─ 1 个 → 自动选中并 RenderLabel
    ├─ 多个 → 用户选择后 RenderLabel
    ├─ 弹框内 PDF 预览（blob URL + iframe）
    └─「打印」→ iframe.contentWindow.print() → 浏览器打印对话框
         └─ print() 调用成功发起 → CreatePrintHistory
```

| 层 | 职责 |
|----|------|
| HMI | 继续负责 `.repx` 设计与上传（本期不变） |
| Backend | 读 Attachment `.repx`、按完工单组装 1 行数据、ExportToPdf；补历史 OrderNo；提供 RenderLabel |
| Web | 入口、选模板、预览 PDF、触发浏览器打印、写历史 |

## Backend

### 依赖

- 引入 **DevExpress XtraReports**（服务端 `LoadLayout` + `ExportToPdf`）
- 部署环境需具备对应运行时与授权

### 新增接口：`POST api/Reporting/RenderLabel`

**请求（建议 DTO：`RenderLabelRequest`）**

| 字段 | 类型 | 说明 |
|------|------|------|
| PrintTemplateId | int | 必填 |
| OrderType | int | 本期固定 `1011` |
| OrderId | int | `ProdCpltOrderId` |
| LabelCount | int | 本期固定 `1`（服务端可忽略客户端值并强制为 1，或校验必须为 1） |
| CurrentUserName | string | 可选；缺省取当前登录用户显示名 |

**响应**

- 优先：`Content-Type: application/pdf` 直接返回 PDF 字节流（便于前端 blob 预览）
- 失败：沿用现有业务异常 / `ExecResult` 错误约定

**服务端逻辑**

1. 校验模板存在，且 `DataSourceName == "ProdCpltOrder"`
2. 校验完工单存在，且已审核（`ReviewedBy` / `ReviewedAt` 有值）
3. 从 Attachment 读取 `.repx`；必要时做与 HMI 类似的布局规范化（程序集路径 / 旧类型名），避免服务端 LoadLayout 失败
4. 按 HMI `ProdCpltOrderDto` 字段名组装 **1 行** `DataTable`（或等价绑定源），填入：
   - `OrderNo`, `OrderDate`, `MfgOrderNo`
   - `ProductCode`, `ProductName`, `ProductModelNo`
   - `AreaCode`, `AreaName`, `DeptCode`, `DeptName`
   - `StorageZoneCode`, `StorageZoneName`, `StorageCellName`
   - `Qty`, `Memo`, `CreatedByName`
   - `ErpStockInOrderNo`, `ErpInspOrderNo`
   - `CurrentUserName`
5. 自定义字段列本期不填
6. `ExportToPdf` 返回

本期实现范围以 **ProdCpltOrder** 为准；其它 DataSource 可后续扩展，接口可预留分支。

### 既有接口复用

| 接口 | 用途 |
|------|------|
| `POST GetPrintTemplateList` | Web 拉模板列表；按 `DataSourceName` 过滤；不依赖返回 `TemplateFile` |
| `POST CreatePrintHistory` | 打印发起成功后写历史 |

### 历史补齐

- `ResolveOrderNo`：增加 `OrderType.ProdCpltOrder` → `ProdCpltOrder.OrderNo`
- 历史列表投影：按现有 MfgOrder/WorkOrder 模式，补完工单相关展示字段（至少单号可解析）

### CreatePrintHistory 约定（Web 调用）

| 字段 | 值 |
|------|-----|
| PrintTemplateId | 所选模板 |
| OrderType | `1011` |
| OrderId | `ProdCpltOrderId` |
| PageCount | `1` |
| DynamicFields | 空 / null |

## Web

### 入口

- 文件：`src/page/MES/ManufacturingExecution/ProdCpltOrderListView.vue`
- 操作列增加「打印」，`v-show` 与撤审同类：`!!row.ReviewedBy`
- 操作列宽度按按钮数量适当加宽

### 打印弹框

建议独立小组件（如 `ProdCpltOrderPrintDialog.vue`），避免列表文件继续膨胀。

| 区域 | 行为 |
|------|------|
| 模板下拉 | 打开时请求列表；过滤 ProdCpltOrder；仅 1 个自动选中并渲染 |
| PDF 预览 | `RenderLabel` → Blob → `URL.createObjectURL` → iframe/embed；换模板重新请求并 revoke 旧 URL |
| 底部 | 「打印」「取消」；无模板 / PDF 未就绪时禁用「打印」 |

**不做**：打印机下拉、张数输入、自定义字段表单、QZ Tray。

### 打印动作

1. 对预览 iframe 调用 `contentWindow.print()`（或等价方式打开浏览器打印 UI）
2. 调用成功发起后请求 `CreatePrintHistory`
3. 浏览器无法可靠区分用户在打印对话框点「确定」还是「取消」——**以发起 print 为准写历史**（已确认可接受）

### 错误提示

- 无模板 / 渲染失败 / 单据未审核 / 打印被拦截 → `$message`，不写历史
- 关闭弹框时释放 blob URL

### i18n

- 复用 `UI.打印`；若缺则补中英文
- 其它提示文案按项目现有 `$t('UI.*')` 风格补充

## 错误边界

| 场景 | 行为 |
|------|------|
| 未审核行 | 不显示「打印」 |
| 无 ProdCpltOrder 模板 | 提示无可选模板，禁用打印 |
| RenderLabel 失败 | 提示错误，无预览 |
| PDF 未加载完 | 禁用「打印」 |
| 浏览器拦截 print | 提示失败，不写历史 |
| 打印对话框取消 | 可能已写历史（浏览器限制，可接受） |

## 验收标准

1. 仅已审核入库记录操作中出现「打印」
2. 弹框只列出 `DataSourceName=ProdCpltOrder` 的模板；仅 1 个时自动选中并出预览
3. 预览 PDF 为该完工单数据、固定 1 张，版式与 HMI 同模板设计一致（字段对齐）
4. 点「打印」弹出浏览器打印界面，可选打印机并出纸
5. 发起打印后产生一条打印历史（OrderType=1011，可解析单号）
6. 无自定义字段输入、无张数输入、无 QZ Tray

## 风险与依赖

- Backend 需具备 **DevExpress 授权与运行时**；若当前 Api 主机无许可证，实现前需先解决授权/部署
- `.repx` 内若嵌入 HMI 程序集绝对路径或 ObjectDataSource 类型，服务端加载需做规范化（对齐 HMI `LoadLayoutSafe`）
- 不同浏览器对 iframe PDF `print()` 支持略有差异；实现时以当前项目目标浏览器验证

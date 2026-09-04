# 打印模板类型：ProdCpltOrder（完工入库单标签）

日期：2026-09-04  
范围：Backend + HMI（仅注册类型与设计器数据源，不含业务打印页）

## 目标

在打印模板管理中新增数据源类型 `ProdCpltOrder`，界面显示名为「完工入库单标签」，支持新建 / 编辑 / 设计模板。

## 非目标

- 不新增完工入库单打印 UI（类似 `UcPackage` / `UcFixedLabel`）
- 不做业务侧取数与打印调用
- 不改数据库表结构（`PrintTemplate.DataSourceName` 已为字符串）

## 约定

| 项 | 值 |
|----|-----|
| 数据源名（存库） | `ProdCpltOrder` |
| 后端字典 Key | `nameof(ProdCpltOrderDto)` → `ProdCpltOrderDto` |
| 界面显示名 | 完工入库单标签 |
| HMI DTO | `Scutum.Hmi.Api.ProdCpltOrderDto` |

## 改动清单

### Backend

- `Scutum.Service/ReportingService.cs` → `GetDataSourceList()`  
  增加：`dsList.Add(nameof(ProdCpltOrderDto), "ProdCpltOrder");`  
  （`ProdCpltOrderDto` 已存在于 `Scutum.Data.Dtos`）

### HMI

1. **新建** `Scutum.Hmi/Api/ProdCpltOrderDto.cs`  
   标签常用字段 + 打印参数 `CurrentUserName`；日期用 `DateTime`（对齐 `WorkOrderDto` / `MfgOrderDto`，便于 .NET 4.8）。

   字段：
   - `ProdCpltOrderId`
   - `OrderNo`
   - `OrderDate`（`DateTime`）
   - `MfgOrderNo`
   - `ProductCode` / `ProductName`
   - `AreaCode` / `AreaName`
   - `StorageZoneCode` / `StorageZoneName`
   - `StorageCellName`
   - `Qty`
   - `Memo`
   - `CreatedByName`
   - `CurrentUserName`

2. **`PrintTemplateCatalog.cs`**  
   - 常量 `DataSourceProdCpltOrder = "ProdCpltOrder"`  
   - `GetDisplayNameForDto` / `GetDisplayNameForDataSource` 映射为「完工入库单标签」

3. **`PrintTemplateService.cs`**  
   - `GetDataSourceOptions` 过滤白名单纳入 `ProdCpltOrder` / `ProdCpltOrderDto`  
   - fallback 字典与 `NormalizeDataSourceOptions` 同步纳入

4. **`LabelReportHelper.cs`**  
   - `IsProdCpltOrderDataSource`  
   - `CreateProdCpltOrderSampleData`  
   - `BindDesignTimeDataSource` 分支  
   - `LoadForPrint(int, IList<ProdCpltOrderDto>)` 重载（为后续打印页预留，本阶段无调用方）

5. **`Scutum.Hmi.csproj`**  
   - `<Compile Include="Api\ProdCpltOrderDto.cs" />`

## 数据流

1. 模板编辑下拉：`PrintTemplateService.GetDataSourceOptions()` → 后端 `GetDataSourceList`（失败则 HMI 回落）→ 过滤后含 ProdCpltOrder  
2. 列表显示：`DataSourceName == "ProdCpltOrder"` → `PrintTemplateCatalog.GetDisplayNameForDataSource` → 「完工入库单标签」  
3. 设计器：按模板 `DataSourceName` 绑定 `CreateProdCpltOrderSampleData()`

## 验收

1. 新建打印模板时，数据源下拉可选「完工入库单标签」  
2. 设计器字段来自 `ProdCpltOrderDto` 示例数据  
3. 模板列表中该类型显示为「完工入库单标签」  
4. 原有 WorkOrder / MfgOrder / FixedLabel 行为不变

## 实现原则

- 最小改动，照搬现有 FixedLabel / MfgOrder 注册模式  
- 不顺手重构无关代码

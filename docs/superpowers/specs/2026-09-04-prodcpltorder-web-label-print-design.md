# Web 完工入库单标签打印（DevExpress PDF）— 已废弃

**状态：Abandoned（2026-09-06）**

## 决策

网页端放弃服务端 DevExpress 标签渲染；**仅保留 HMI 的 DevExpress 打印**。

- Backend：已移除 `POST api/Reporting/RenderLabel` 及 `DevExpress.Reporting.Core` 等依赖。
- Web：由前端工程师自行清理打印入口/弹框（不在本 Backend 变更范围内）。
- HMI：打印模板设计、上传、本地渲染打印保持不变。
- Backend 仍保留：打印模板 CRUD、`UpdateReportTemplateFile`、数据源列表（含 `ProdCpltOrder`）、打印历史 API。

## 废弃原因

线上为 Linux Docker（`aspnet:8.0`）。`System.Drawing.Common` 在 .NET 7/8 非 Windows 上不可用；当前 DevExpress **21.2** 无 Skia 跨平台引擎（需 ≥22.2）。在不升级授权/版本的前提下，Web 服务端 DX 渲染不可行。

## 原设计摘要（存档）

原目标：Web 完工视图对已审核完工单选 `DataSourceName=ProdCpltOrder` 模板，Backend `LoadLayout` + `ExportToPdf`，浏览器预览后打印并写历史。实现细节见 git 历史中本文件早期版本。

# SPC 分析报表 Implementation Plan

> **For agentic workers:** Inline execution in this session (user requested start coding). Steps use checkbox syntax.

**Goal:** 在「统计过程分析」页实现一页式 SPC 报表（I-MR 算法、界面称 X̄-R），后端统一计算。

**Architecture:** `SpcCalculator`（纯算法）+ `QualityMgmtService` 取样/编排 + 两个 API；前端改造 `StatisticalProcessAnalysis.vue`。

**Tech Stack:** .NET 8 / EF Core / Vue 3 / Element Plus / ECharts / html2canvas

**Spec:** `docs/superpowers/specs/2026-10-21-spc-analysis-report-design.md`

## Global Constraints

- 检验单状态：110 + 200；日期字段：`InspOrderDate`；车间：工单→工作中心→Area
- 明细匹配：选中项目的 `InspItemName`（跨 SIP 版本），规格取选中 SIP 项目
- 不提交 git（除非用户要求）；不做产线/Excel/文字评价

---

### Task 1: SpcCalculator + 单测

**Files:**
- Create: `Scutum.Core/Spc/SpcCalculator.cs`
- Create: `Scutum.Core.Tests/SpcCalculatorTests.cs` + csproj，加入 sln

- [x] 实现 I-MR / 能力 / 直方图
- [x] `dotnet test` 覆盖 n=0/1、多点、单侧规格

### Task 2: DTO + Service + Controller

**Files:**
- Create: `Scutum.Data.Dtos/SpcAnalysisReportDto.cs`
- Modify: `IQualityMgmtService.cs`, `QualityMgmtService.cs`, `QualityMgmtController.cs`

- [x] `GetSpcSipInspItems` / `GetSpcAnalysisReport`

### Task 3: 前端报表页

**Files:**
- Modify: `StatisticalProcessAnalysis.vue`
- Modify: `zh-CN.js` / `en.js`（缺文案时）

- [x] 筛选 + 布局 + ECharts + 导出 PNG

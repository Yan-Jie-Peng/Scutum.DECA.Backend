# Indicator 时间维与适用 Area Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 为 Indicator 增加时间维度与适用 Area 配置，并在 IndicatorDef 弹窗维护、Cube 聚合时生效。

**Architecture:** 两张关联表挂 Indicator；Def 保存同事务先删后插；AggregateIndicatorCube 按启用时间维与 Area 白名单过滤（Site 仅汇总已选 Area 事实）。

**Tech Stack:** .NET / EF Core / PostgreSQL / Vue 2 + Element Plus

**Spec:** `docs/superpowers/specs/2026-12-07-indicator-time-area-scope-design.md`

## Global Constraints

- 配置挂 Indicator；空关联 = 不聚合；不强制至少勾选
- 前端入口仅 IndicatorDef.vue；权限沿用 PRF.IndicatorDef.*
- 迁移为已有 Indicator 全开时间维+全 Area

### Task 1: 实体 + Context + SQL

**Files:**
- Create: `Scutum.Data.Models/IndicatorTimeGranularity.cs`
- Create: `Scutum.Data.Models/IndicatorArea.cs`
- Create: `Documents/DB Design/indicator_time_area_scope.sql`
- Modify: `Indicator.cs`, `Area.cs`, `ScutumContext.cs`

- [x] 实体、DbSet、Fluent 配置、建表+种子 SQL

### Task 2: DTO + Service 保存/查询

**Files:**
- Modify: `PerfAnalysisDto.cs`, `PerfAnalysisService.cs`

- [x] DTO 增加 TimeGranularities/AreaIds 与摘要字段
- [x] Create/Update IndicatorDef 同步关联表
- [x] 查询填充配置与摘要

### Task 3: AggregateIndicatorCube 过滤

**Files:**
- Modify: `PerfAnalysisService.cs` AggregateIndicatorCube / BuildFactGroups

- [x] 空 T 或空 A 跳过；时间维取交集；事实按 Area 过滤后分组（含 Site）

### Task 4: 前端 IndicatorDef

**Files:**
- Modify: `IndicatorDef.vue`, `indicatorDef.js`, `zh-CN.js` / `en.js`（缺文案时）

- [x] 弹窗时间维 checkbox + Area 多选；列表摘要列；保存提交数组

### Task 5: 验证

- [x] 后端编译；前端无语法明显错误

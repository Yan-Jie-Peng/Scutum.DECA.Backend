# 问题 / 关注 / 回复（知识库）接口设计

日期：2026-08-20  
模块：系统管理（SystemMgmt）  
状态：待实现

## 1. 背景与目标

在 `SystemMgmtController` 中提供问题发布、关注、回复能力，支撑知识库场景：

- 发布问题（可多附件），不支持编辑；停用即逻辑删除，可再启用
- 用户关注 / 取消关注（同一用户同一问题最多一次；只能取消自己的关注）
- 回复问题（可多附件）；用户只能逻辑删除自己的回复
- 单独提供公开/取消公开、启用/停用接口
- 查询：问题列表 + 问题详情（含附件、关注明细、未删除回复及回复附件）

权限（如谁可停用/公开）由现有权限体系控制，业务层不写死「仅创建人」。  
当前操作用户由接口入参 `UserId` 传入，不从 JWT/登录态解析。

## 2. 方案选择

挂在现有 `SystemMgmtController` + `ISystemMgmtService` / `SystemMgmtService`（方案 A）。

不新建独立 Controller/Service。

## 3. 数据约定

### 3.1 表（已有模型）

| 表 | 关键字段 | 说明 |
|---|---|---|
| Question | TitleName, QuestionDescription, IsPublic, IsEnable, CreateBy, CreateAt, Memo | 不加 `IsDelete`；`IsEnable=false` 表示停用/逻辑删除 |
| QuestionAttention | QuestionId, UserId | 同一用户同一问题业务上最多一条 |
| Answer | QuestionId, AnswerContent, CreateBy, CreateAt, IsDelete, Memo | `IsDelete=true` 为逻辑删除 |
| Attachment | SourceType, SourceId, ServerPath, … | 复用现有附件表 |

### 3.2 附件

两步模式（与 Eq 等一致）：

1. 先调用 `ServerController.Upload` 得到相对路径
2. 发布问题 / 回复时在 DTO 中带 `List<AttachmentDto>`（主要使用 `ServerPath`）
3. 落库：`SourceType` 为 `"Question"` 或 `"Answer"`，`SourceId` 为对应主键

停用问题或逻辑删除回复时，不强制物理删除附件文件或 Attachment 记录。

### 3.3 DTO

- `Question` Dto：基础字段 + 创建人 Code/Name；可携带附件列表、关注明细（`QuestionAttention`）、回复列表（`Answer`）
- **不增加** `IsAttended`；前端根据关注明细自行判断当前用户是否已关注
- `Answer` Dto：基础字段 + 创建人 Code/Name + 附件列表
- `QuestionAttention` Dto：关注明细字段

## 4. 接口清单

归属：`SystemMgmtController` → `ISystemMgmtService` / `SystemMgmtService`  
返回：统一 `ExecResult` / `ExecResult<T>`，风格对齐现有 User 接口。

| Action | 说明 |
|---|---|
| CreateQuestion | 发布问题；实体含 CreateBy；服务端写 CreateAt；可选多附件；默认 IsEnable=true（除非入参明确指定） |
| GetQuestionList | 问题列表；默认仅 `IsEnable=true`；每条可携带关注明细 |
| GetQuestionById | 详情：问题 + 附件 + 关注明细 + 未删除回复（含回复附件） |
| SetQuestionPublic | 入参：QuestionId + IsPublic；仅更新 IsPublic |
| EnableQuestionById | 入参：QuestionId；IsEnable=true |
| DisableQuestionById | 入参：QuestionId；IsEnable=false（逻辑删除）；允许之后再启用 |
| AttendQuestion | 入参：UserId、QuestionId |
| CancelAttendQuestion | 入参：UserId、QuestionId；仅删除该用户自己的关注记录 |
| CreateAnswer | 入参实体含 CreateBy（UserId）、QuestionId、内容、可选附件 |
| DeleteAnswerById | 入参：AnswerId、UserId；仅当 Answer.CreateBy == UserId 时允许逻辑删除 |

**明确不做：**

- Question 编辑
- Answer 编辑
- Question 独立 `IsDelete` 字段
- 从登录态自动取当前用户

## 5. 业务规则

### 5.1 Question

- 标题必填
- 发布时：`CreateBy` 取自入参实体；`CreateAt` 由服务端写当前时间
- 列表与详情默认只面向启用中的问题；停用问题按「未找到」类业务异常处理（与默认列表一致）
- SetQuestionPublic 只改 IsPublic；Enable/Disable 只改 IsEnable
- 停用后的问题：不允许再关注、不允许再回复

### 5.2 QuestionAttention

- 已关注再次 Attend：幂等成功（不插入第二条）
- Cancel：只取消「入参 UserId + QuestionId」对应记录；无记录则幂等成功
- 不能取消他人关注（无匹配本人记录时不删他人数据）

### 5.3 Answer

- 仅允许对启用中的问题回复
- Delete：仅 CreateBy == 入参 UserId 且尚未删除的记录可设 IsDelete=true；否则抛 BusinessException
- 详情中的回复列表过滤 IsDelete=false

### 5.4 当前用户

所有需要「当前用户」的场景（创建人、关注人、取消关注、删回复）一律使用接口传入的 `UserId`。

## 6. 分层改动范围

| 层 | 改动 |
|---|---|
| Scutum.Data.Dtos | 完善 Question / Answer / QuestionAttention；按需引用 AttachmentDto |
| Scutum.IService | ISystemMgmtService 增加方法签名 |
| Scutum.Service | SystemMgmtService 实现业务 |
| Scutum.Api | SystemMgmtController 增加 Action |
| Model / Context | 三表已存在则少改；Attention 唯一性以业务保证为主，DB 唯一索引可选 |

## 7. 边界与异常

| 场景 | 处理 |
|---|---|
| 问题不存在或已停用（查询默认路径） | BusinessException（如「未找到记录」） |
| 对停用问题关注/回复 | BusinessException |
| 取消他人关注 | 不删除他人记录；无本人记录则幂等成功 |
| 删除他人回复 | BusinessException |
| 重复关注 | 幂等成功 |
| 附件路径为空 | 跳过该条，不写入 Attachment |

## 8. 测试要点

- 发布带多附件 → 详情可见 Question 附件
- 关注两次 → 仅一条 Attention；取消后可再关注
- 用 UserA 关注，用 UserB 取消同一问题 → UserA 关注仍在
- 回复带附件 → 详情可见；删自己的回复后详情不再返回；删他人回复失败
- 停用问题后列表不可见；不可再关注/回复；启用后恢复
- 公开接口仅改变 IsPublic，不影响 IsEnable

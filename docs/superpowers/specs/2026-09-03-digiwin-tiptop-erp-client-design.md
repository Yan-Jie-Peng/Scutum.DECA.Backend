# 鼎捷 TipTop ERP WebService 客户端封装设计

日期：2026-09-03  
模块：独立类库 Scutum.Erp  
状态：已实现

## 1. 背景与目标

进联电子 ERP（鼎捷 TipTop / GP）以 SOAP WebService（`TIPTOPServiceGateWay`）提供 **FQC 推送** 与 **完工入库** 两个接口，供 MES 在"完工入库审核"环节调用。本次目标：

- 新建独立类库 `Scutum.Erp`，封装两个 WebService 方法为可复用的强类型客户端；
- 使调用方以同步应答方式使用：调用一次，当场由 ERP 返回 `code="0"` 判定成败；
- **不接入** 现有审核/质检业务代码；现有 AdapterDb 中间库通道保留不动。

后续（不在本次范围）将按语义接入：完工入库审核时先推 FQC、推送成功后推完工入库，并将 FQC 返回单号填入入库明细 `FQCNO`。

## 2. 接口规格（据《B.02 进联电子鼎捷接口开发规格书 PhaseII V0.3》）

命名空间：`http://www.dsc.com.tw/tiptop/TIPTOPServiceGateWay`
外层 SOAP：`http://schemas.xmlsoap.org/soap/envelope/`

通用报文形态（示例为完工入库）：

```xml
<soapenv:Envelope ...>
  <soapenv:Body>
    <tip:CreateWOStockinDataRequest>
      <tip:request><![CDATA[
        <Request>
          <Access>
            <Authentication user="00036" password=""/>
            <Connection application="CRM" source="192.168.1.14"/>
            <Organization name="SH01"/>
            <Locale language="zh_cn"/>
          </Access>
          <RequestContent>
            <Document>
              <RecordSet id='1'>
                <Master name='sfu_file'> ... </Master>
                <Detail name='sfv_file'> ... </Detail>
              </RecordSet>
            </Document>
          </RequestContent>
        </Request>
      ]]></tip:request>
    </tip:CreateWOStockinDataRequest>
  </soapenv:Body>
</soapenv:Envelope>
```

通用返回形态：`<fjs1:xxxResponse><fjs1:response><![CDATA[<Response> ... <Status code="0" sqlcode="0" description="..."/> ... <Record><Field name="qcf01" value="FQC单号"/></Record> ... ]]></fjs1:response></fjs1:xxxResponse>`。

**判定规则（文档明确）**：`Status.code = "0"` 才算调用成功，同时返回单号位于 `<Record>` 内 `<Field name="qcf01"|"sfu01" value="..."/>`；`code != "0"`（如 `aqc-040`、`asf-675`）为 ERP 业务拒绝，`description` 即失败原因。

### 2.1 CreateFQCData（推 FQC 单头）

| 字段 name | 说明 | 示例 |
|---|---|---|
| FQCNO | FQC 单号前缀/单号 | HWBA |
| MfgOrderNo | 制造订单号 | HV1A-230222093 |
| InspectType | 检验类型 | N |
| NG_Flag | 是否不良标记 | N |
| InspectDate | 检验日期 | 2026/08/30 |
| InspectTime | 检验时间 | 21:20 |
| InspectSampleQTY | 送验量 | 1000 |
| OKQTY | 合格量 | 1000 |
| InspectResult | 检验结论 | 1 |
| InspectEmpNO | 检验员工号 | 55452 |
| OtherReason | 其它原因 | 空格 |
| InspectHour | 检验工时 | 8 |
| ConfirmEmpNO | 确认人工号 | 空格 |

成功返回 `qcf01` = FQC 单号。

### 2.2 CreateWOStockinData（完工入库，单头 + 多明细）

单头 `Master name='sfu_file'`：

| 字段 name | 说明 | 示例 |
|---|---|---|
| InStockType | 入库类型 | HWAA |
| InStockDate | 入库日期 | 2026/08/31 |
| dept | 部门 | 10000000 |
| EmpNO | 操作员工号 | 00036 |
| Remark | 备注 | 成品入库 |

明细 `Detail name='sfv_file'`（可多条，按"单个 Detail 下多个 `Record`、`SEQ` 递增"处理，与文档单条示例同构；多条并列的确切格式待 ERP 联调确认）：

| 字段 name | 说明 | 示例 |
|---|---|---|
| SEQ | 序号 | 1 |
| FQCNO | FQC 单号（与 FQC 接口联动） | HWBA-260830001 |
| MfgOrderNo | 制造订单号 | HV1A-230222093 |
| StorageZoneCode | 库区编码 | S1C |
| BatchNo | 批次号 | B20260831-01 |
| sfv06 | 扩展字段 | 空格 |
| QTY | 入库数量 | 100 |
| ProductID | 产品编号 | 空格 |
| Remark | 明细备注 | 测试品 |

成功返回 `sfu01` = 入库单号。

## 3. 结构方案

新建独立类库 `Scutum.Erp/Scutum.Erp.csproj`，并入 `Scutum2.DECA.Backend.sln`。

- `TargetFramework` net8.0、`LangVersion` 12、`Nullable` enable、`ImplicitUsings` enable（对齐 Scutum.AdapterDb）；
- 生成 XML 文档注释（对齐 Scutum.Core 便于 Swagger 注释）；
- 引用仅：`Microsoft.Extensions.Configuration.Abstractions`、`Microsoft.Extensions.Configuration.Binder`、`Microsoft.Extensions.DependencyInjection.Abstractions`；
- **不引用** Core / EF / Npgsql / Quartz，避免把数据栈依赖拖进审核同步调用链；
- `Scutum.Api` 增加对该工程的 `ProjectReference` 并注册 DI；未来 `Scutum.Service` 需接入时再增加引用。

## 4. 文件布局与类型设计

```
Scutum.Erp/
  Scutum.Erp.csproj
  DigiwinTiptopOptions.cs            // 强类型配置
  ErpSettingsKeys.cs                 // 配置键常量
  ErpSettingsExtensions.cs           // 从 IConfiguration 读取/绑定 Options
  ServiceCollectionExtensions.cs     // AddScutumErp(IServiceCollection, IConfiguration)
  IDigiwinGatewayClient.cs           // 对外接口
  DigiwinGatewayClient.cs            // SOAP 客户端实现（含信封组装与解析）
  DigiwinGatewayException.cs         // 传输/协议异常
  DigiwinCallResult.cs               // 通用返回（泛型）
  DigiwinCommonXml.cs                // 通用 Access 段 / 字段元素组装帮助（内部）
  Models/
    CreateFqcDataRequest.cs
    CreateWoStockinRequest.cs
    WoStockinDetail.cs
```

命名空间统一 `Scutum.Erp`（含子目录 `Scutum.Erp.Models`）。

### 4.1 对外接口

```csharp
public interface IDigiwinGatewayClient
{
    Task<DigiwinCallResult<string>> CreateFqcDataAsync(CreateFqcDataRequest request, CancellationToken ct = default);
    Task<DigiwinCallResult<string>> CreateWoStockinAsync(CreateWoStockinRequest request, CancellationToken ct = default);
}
```

### 4.2 请求模型

`CreateFqcDataRequest`、`CreateWoStockinRequest`、`WoStockinDetail` 的属性名与 ERP `Field name` 一一对应（大小写按文档：`FQCNO`、`NG_Flag`、`QTY`、`ProductID`、`EmpNO` 等），带中文 `///` 注释。所有值类型为 `string`：ERP 报文对日期 `yyyy/MM/dd`、时间 `HH:mm`、数量（字符串数字）格式严格，由调用方给出 ERP 期望格式，封装不做隐式转换（避免区域性小数/日期坑）。

### 4.3 返回模型

```csharp
public sealed class DigiwinCallResult<T>
{
    public bool Success { get; init; }          // Status.code == "0"
    public string Code { get; init; }           // Status.code
    public string SqlCode { get; init; }        // Status.sqlcode
    public string Description { get; init; }    // Status.description（业务拒绝原因）
    public T ReturnValue { get; init; }         // code="0" 时 FQC/入库单号
    public string RawResponseXml { get; init; } // 原始响应（日志/排错）
}
```

### 4.4 异常与失败语义

| 场景 | 表现 |
|---|---|
| 网络/超时/HTTP 非成功/报文不可解析 | 抛 `DigiwinGatewayException`（传输层，可重试） |
| ERP 返回 `code != "0"` | **不抛异常**，返回 `DigiwinCallResult { Success=false }`，Description 携带原因 |
| `code="0"` 但未取到单号 | 按失败处理（`Success=false`，Description 说明） |

## 5. 报文组装与解析

- 统一入口 `SendCoreAsync(string actionName, XDocument documentXml, CancellationToken)`：
  1. `DigiwinCommonXml.BuildRequestDocument(requestXml)`：固定 `<Access>` 段（值取 Options）+ `<RequestContent><Document>...</Document></RequestContent>` 包成 `<Request>`；
  2. 请求模型序列化为 `Master`/`Detail` + `Field name/value` 结构（完工入库含单头 Master + 明细 Detail；FQC 仅单头 Master）；
  3. 业务 XML 放入 CDATA，组装 SOAP 信封后经 `HttpClient` POST（`text/xml`、UTF-8、`SOAPAction` 与超时均按文档/Options）；
  4. 响应按 `local-name` 定位 `response` 取 CDATA → 解析 `<Status>` 与 `<Record>/<Field>`；
  5. 映射为 `DigiwinCallResult<string>`（`RawResponseXml` 记录解析前原文）。
- 客户端实例持有一个 `HttpClient`（构造注入 Options 并配置 Timeout），与项目 `Scutum.Core/HttpHelper` 同风格，不引 `Microsoft.Extensions.Http`。

## 6. 配置

沿用项目集中配置风格，新增键（`AppSettings:` 前缀，与 `AppSettingsKeys` 并存；常量集中在 Erp 内 `ErpSettingsKeys`）：

| 键 | 说明 | 示例 |
|---|---|---|
| DigiwinTiptopUrl | 网关地址（`TIPTOPServiceGateWay` 完整端点，需与 ERP 现场确认） | 待现场提供 |
| DigiwinTiptopUser / Password | 认证账号 | 00036 / （空） |
| DigiwinTiptopApplication | Connection.application | CRM |
| DigiwinTiptopSource | Connection.source | MES 服务器 IP |
| DigiwinTiptopOrganization | Organization.name | SH01 |
| DigiwinTiptopLocale | Locale.language | zh_cn |
| DigiwinTiptopTimeout | HTTP 超时秒数 | 30 |

`ErpSettingsExtensions.GetDigiwinTiptopOptions(IConfiguration)` 返回 `DigiwinTiptopOptions`；`DigiwinTiptopUrl` 可留空（此时客户端可注入但调用即提示未配置）。

## 7. DI 注册

`ServiceCollectionExtensions.AddScutumErp(IServiceCollection, IConfiguration)`：
- 绑定 Options 并注册为 Singleton；
- 注册 `IDigiwinGatewayClient` 为 Singleton（内部单 HttpClient）；
- 始终注册（即使 `Url` 为空）：网关地址校验延迟到 `DigiwinGatewayClient` 实际调用时，抛出 `DigiwinGatewayException` 提示未配置。保证依赖客户端的 Controller 在未配置环境下仍可实例化、其余接口不受影响。

`Scutum.Api/Startup.ConfigureServices` 中 `services.AddScutumAdapterDb(...)` 附近新增一行调用。

## 8. 测试

> 说明：初始实现含 `Scutum.Erp.Tests`（10 用例，文档示例报文基线）。经团队决定，单测不保留，该工程已移除；若未来需要离线验证报文，可参照本段重建。

新建 `Scutum.Erp.Tests`（xUnit，net8.0）加入 sln，仅引用 `Scutum.Erp`：

- 以文档两份示例报文为基线：成功响应解析（FQC/入库各自 code="0" 取单号）；
- 失败响应解析（`aqc-040` / `asf-675` → `Success=false` + Description）；
- 请求模型序列化为 `Field name/value` 结构（含多明细）匹配文档 XML；
- 组装 Envelope 的结构性断言（namespace、CDATA 包络、方法节点名）。

不依赖真实 ERP，`dotnet test` 离线可跑。

## 9. 边界与不做的事

- 不修改 `ProdCpltOrder` 审核 / FQC（`InspOrder`）既有代码与数据流；
- 不调整 AdapterDb 中间库通道（TxProductInfo 等继续走原链路）；
- 本次不落库调用记录/Outbox，不在本次范围内做自动重试（重试语义待接入审核流时另行设计，需结合 ERP 单据幂等）；
- `RawResponseXml` 为 ERP 响应原文，仅用于排错与日志；新增的透传接口会将其一并返回给已登录调用方，供联调排查，公网/低权限开放前需评估。
- 新增的 ERP 透传接口是"直接调用 ERP 网关"，不触发 / 依赖审核等业务状态变更。

## 10. 透传接口（后增）

在既有 Controller 上新增两个可直接调用 ERP 网关的接口（未接入业务流）：

| Controller | 接口 | 说明 |
|---|---|---|
| `QualityMgmtController` | `POST api/QualityMgmt/CreateErpFqc` | body：`CreateFqcDataRequest`；返回 `ExecResult<DigiwinCallResult<string>>`，成功时 `ReturnValue` 为 FQC 单号(qcf01) |
| `OrderMgmtController` | `POST api/OrderMgmt/CreateErpWoStockin` | body：`CreateWoStockinRequest`；返回 `ExecResult<DigiwinCallResult<string>>`，成功时 `ReturnValue` 为入库单号(sfu01) |

两接口均注入 `IDigiwinGatewayClient`；ERP 业务拒绝（`code != "0"`）随 `Success=false` 正常返回，传输/协议/未配置异常抛 `DigiwinGatewayException` 由 `GlobalExceptionFilter` 转为 `ExecStatus.Error`。

> 注：接口位置放 `QualityMgmt`（FQC）与 `OrderMgmt`（完工入库）按需求指定；若后续希望归并到独立 Erp 控制器或在 Service 层编排，可再调整。

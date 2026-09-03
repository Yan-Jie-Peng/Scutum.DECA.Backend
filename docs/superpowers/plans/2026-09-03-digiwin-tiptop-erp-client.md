# 鼎捷 TipTop ERP WebService 客户端实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: 使用 superpowers:executing-plans 按任务逐一实现。步骤用 `- [ ]` 跟踪。

**Goal:** 新建独立类库 `Scutum.Erp`，封装鼎捷 TIPTOPServiceGateWay 的 FQC 与完工入库两个 WebService 方法为强类型客户端，并以同步应答（`code="0"`）判定成败，本次不接入业务。

**Architecture:** 独立类库 `Scutum.Erp`（net8.0），对外暴露 `IDigiwinGatewayClient`；请求模型序列化为文档规定的 `Master/Detail + Field` XML 并包 CDATA SOAP 信封，经单 `HttpClient` POST；响应按 `local-name` 提取 CDATA 后解析 `<Status code>` 与 `<Record><Field>`。配置沿用集中式 `AppSettings:` 键，`Startup` 加一行注册；测试用文档示例报文离线断言。

**Tech Stack:** .NET 8 / C# 12、`System.Net.Http`、`System.Xml.Linq`、中心包管理（`Directory.Packages.props`）、xUnit（测试）。

## Global Constraints

- 所有 csproj 使用 `Directory.Packages.props` 中心包管理，包引用不带 `Version`；新增包版本必须加进 `Directory.Packages.props`。
- `net8.0` / `LangVersion 12` / `Nullable enable` / `ImplicitUsings enable`。
- `Scutum.Erp` 仅引用三个 `Microsoft.Extensions.*` 包（Configuration.Abstractions / Configuration.Binder / DependencyInjection.Abstractions），**不引用** Core/EF/Npgsql/Quartz。
- 命名空间：`Scutum.Erp`、`Scutum.Erp.Models`。
- 请求模型属性名为字符串（对齐 ERP `Field name` 大小写），值类型 `string`，不做隐式格式转换。
- 成功判定：`Status.code == "0"` 且取到返回单号；业务拒绝返回 `Success=false` 不抛异常；网络/超时/协议异常抛 `DigiwinGatewayException`。
- 中文 XML 文档注释；文件名/目录见各 Task。

---

## 文件总览

**新增（Scutum.Erp 类库）**
- `Scutum.Erp/Scutum.Erp.csproj`
- `Scutum.Erp/DigiwinTiptopOptions.cs` — 强类型配置
- `Scutum.Erp/ErpSettingsKeys.cs` — 配置键常量
- `Scutum.Erp/ErpSettingsExtensions.cs` — `IConfiguration` 读取 Options
- `Scutum.Erp/ServiceCollectionExtensions.cs` — DI 注册 `AddScutumErp`
- `Scutum.Erp/IDigiwinGatewayClient.cs` — 对外接口
- `Scutum.Erp/DigiwinGatewayClient.cs` — SOAP 客户端（信封组装 + 响应解析）
- `Scutum.Erp/DigiwinGatewayException.cs` — 传输/协议异常
- `Scutum.Erp/DigiwinCallResult.cs` — 统一返回（泛型）
- `Scutum.Erp/Internal/DigiwinPayloadBuilder.cs` — 请求模型 → `<Request>` XML 构造
- `Scutum.Erp/Models/CreateFqcDataRequest.cs`
- `Scutum.Erp/Models/CreateWoStockinRequest.cs`
- `Scutum.Erp/Models/WoStockinDetail.cs`

**新增（Scutum.Erp.Tests）**
- `Scutum.Erp.Tests/Scutum.Erp.Tests.csproj`
- `Scutum.Erp.Tests/DigiwinPayloadBuilderTests.cs`
- `Scutum.Erp.Tests/DigiwinResponseParserTests.cs`
- `Scutum.Erp.Tests/TestSamples.cs`（文档示例报文常量）

**修改**
- `Directory.Packages.props`（+ DI/测试包版本）
- `Scutum2.DECA.Backend.sln`（+2 工程）
- `Scutum.Api/Scutum.Api.csproj`（+ProjectReference `Scutum.Erp`）
- `Scutum.Api/Startup.cs`（+`AddScutumErp`）

---

### Task 1: 类库工程骨架 + 中心包版本 + sln 条目

**Files:**
- Create: `Scutum.Erp/Scutum.Erp.csproj`
- Modify: `Directory.Packages.props`
- Modify: `Scutum2.DECA.Backend.sln`

**Interfaces:**
- Produces: 可 `dotnet build Scutum.Erp` 的空类库，为后续 Task 提供文件落点。

- [ ] **Step 1: 创建 csproj**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <LangVersion>12.0</LangVersion>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <GenerateDocumentationFile>True</GenerateDocumentationFile>
    <NoWarn>$(NoWarn);1591</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.Extensions.Configuration.Abstractions" />
    <PackageReference Include="Microsoft.Extensions.Configuration.Binder" />
    <PackageReference Include="Microsoft.Extensions.DependencyInjection.Abstractions" />
  </ItemGroup>
</Project>
```

- [ ] **Step 2: 在 `Directory.Packages.props` 的 JSON/Config 区块补版本**

```xml
<PackageVersion Include="Microsoft.Extensions.DependencyInjection.Abstractions" Version="8.0.2" />
```

- [ ] **Step 3: 把工程加入 sln**（沿用既有 `Project(...)` 行格式，Guid 全新）

```
Project("{9A19103F-16F7-4668-BE54-9A1E7A4F7556}") = "Scutum.Erp", "Scutum.Erp\Scutum.Erp.csproj", "{A1B2C3D4-0000-0000-0000-000000000001}"
```

并加 Solution 配置/依赖段（`Debug|Any CPU` / `Release|Any CPU`，`ActiveCfg` + `Build.0`）。**不手工改 sln**，改用命令：

```powershell
dotnet sln Scutum2.DECA.Backend.sln add Scutum.Erp/Scutum.Erp.csproj
```

- [ ] **Step 4: 验证**

Run: `dotnet build Scutum.Erp/Scutum.Erp.csproj`
Expected: Build succeeded（空库）。

- [ ] **Step 5: Commit**

```powershell
git add Directory.Packages.props Scutum.Erp Scutum2.DECA.Backend.sln
git commit -m "feat(erp): Scutum.Erp 类库骨架"
```

---

### Task 2: 强类型配置 + 配置键 + 读取扩展

**Files:**
- Create: `Scutum.Erp/DigiwinTiptopOptions.cs`
- Create: `Scutum.Erp/ErpSettingsKeys.cs`
- Create: `Scutum.Erp/ErpSettingsExtensions.cs`

**Interfaces:**
- Consumes: `Scutum.Erp.csproj`（Task 1）
- Produces:
  - `public sealed class DigiwinTiptopOptions`
  - `public static class ErpSettingsKeys`（`Section = "AppSettings"`，各 `const string` 全名）
  - `public static class ErpSettingsExtensions { public static DigiwinTiptopOptions GetDigiwinTiptopOptions(this IConfiguration configuration) }`

- [ ] **Step 1: `DigiwinTiptopOptions.cs`**（可空字符串，Bind 后运行时校验）

```csharp
namespace Scutum.Erp;

/// <summary>鼎捷 TIPTOPServiceGateWay 客户端配置。</summary>
public sealed class DigiwinTiptopOptions
{
    /// <summary>WebService 网关地址（完整端点，与 ERP 确认）。为空视为未启用。</summary>
    public string? Url { get; set; }
    /// <summary>Access/Authentication.user。</summary>
    public string? User { get; set; }
    /// <summary>Access/Authentication.password。</summary>
    public string? Password { get; set; }
    /// <summary>Access/Connection.application。</summary>
    public string? Application { get; set; }
    /// <summary>Access/Connection.source。</summary>
    public string? Source { get; set; }
    /// <summary>Access/Organization.name。</summary>
    public string? Organization { get; set; }
    /// <summary>Access/Locale.language。</summary>
    public string? Locale { get; set; }
    /// <summary>HTTP 超时秒数，默认 30。</summary>
    public int TimeoutSeconds { get; set; } = 30;
}
```

- [ ] **Step 2: `ErpSettingsKeys.cs`**（`AppSettings:` 前缀，全名常量）

`DigiwinTiptopUrl`、`DigiwinTiptopUser`、`DigiwinTiptopPassword`、`DigiwinTiptopApplication`、`DigiwinTiptopSource`、`DigiwinTiptopOrganization`、`DigiwinTiptopLocale`、`DigiwinTiptopTimeout`，值形如 `"AppSettings:DigiwinTiptopUrl"`。

- [ ] **Step 3: `ErpSettingsExtensions.cs`**

```csharp
using Microsoft.Extensions.Configuration;

namespace Scutum.Erp;

/// <summary>读取鼎捷 ERP 网关配置。</summary>
public static class ErpSettingsExtensions
{
    /// <summary>从配置读取 <see cref="DigiwinTiptopOptions"/>；未配置或超时无效时取默认 30。</summary>
    public static DigiwinTiptopOptions GetDigiwinTiptopOptions(this IConfiguration configuration)
    {
        var timeout = configuration.GetValue<int?>(ErpSettingsKeys.DigiwinTiptopTimeout);
        return new DigiwinTiptopOptions
        {
            Url = configuration[ErpSettingsKeys.DigiwinTiptopUrl],
            User = configuration[ErpSettingsKeys.DigiwinTiptopUser],
            Password = configuration[ErpSettingsKeys.DigiwinTiptopPassword],
            Application = configuration[ErpSettingsKeys.DigiwinTiptopApplication],
            Source = configuration[ErpSettingsKeys.DigiwinTiptopSource],
            Organization = configuration[ErpSettingsKeys.DigiwinTiptopOrganization],
            Locale = configuration[ErpSettingsKeys.DigiwinTiptopLocale],
            TimeoutSeconds = timeout is > 0 ? timeout.Value : 30
        };
    }
}
```

> 说明：配置键尾段带 `DigiwinTiptop` 前缀，`IConfiguration.Bind` 无法按去前缀自动映射，故采用与仓库 `AppSettingsExtensions` 一致的逐个 `configuration[key]` 直读（此处为计划修订，取代原 Bind 写法）。

- [ ] **Step 4: 验证**：`dotnet build Scutum.Erp/Scutum.Erp.csproj` → Build succeeded。
- [ ] **Step 5: Commit**（`feat(erp): 鼎捷网关配置类型与读取`）

---

### Task 3: 请求/返回/异常类型

**Files:**
- Create: `Scutum.Erp/DigiwinGatewayException.cs`
- Create: `Scutum.Erp/DigiwinCallResult.cs`
- Create: `Scutum.Erp/Models/CreateFqcDataRequest.cs`
- Create: `Scutum.Erp/Models/CreateWoStockinRequest.cs`
- Create: `Scutum.Erp/Models/WoStockinDetail.cs`

**Interfaces:**
- Consumes: —
- Produces:
  - `public class DigiwinGatewayException : Exception`（消息携带 stage 描述）
  - `public sealed class DigiwinCallResult<T>`（`Success/Code/SqlCode/Description/ReturnValue/RawResponseXml`，`init`）
  - `public sealed class CreateFqcDataRequest`（见下）
  - `public sealed class CreateWoStockinRequest`
  - `public sealed class WoStockinDetail`
  - 静态工厂 `public static DigiwinCallResult<T> Fail(string code, string sqlCode, string description, string rawXml)`

- [ ] **Step 1: `DigiwinGatewayException.cs`**

```csharp
namespace Scutum.Erp;

/// <summary>调用鼎捷网关时的传输/协议异常（网络、超时、HTTP 非 2xx、报文不可解析）。</summary>
public class DigiwinGatewayException : Exception
{
    public DigiwinGatewayException(string message) : base(message) { }
    public DigiwinGatewayException(string message, Exception inner) : base(message, inner) { }
}
```

- [ ] **Step 2: `DigiwinCallResult.cs`**（含 `Success` 便捷工厂）

```csharp
namespace Scutum.Erp;

/// <summary>鼎捷网关统一调用结果。</summary>
public sealed class DigiwinCallResult<T>
{
    /// <summary>Status.code 是否为 "0"。</summary>
    public bool Success { get; init; }
    /// <summary>Status.code。</summary>
    public string Code { get; init; } = string.Empty;
    /// <summary>Status.sqlcode。</summary>
    public string SqlCode { get; init; } = string.Empty;
    /// <summary>Status.description（业务拒绝原因）。</summary>
    public string Description { get; init; } = string.Empty;
    /// <summary>成功时返回单号（FQC：qcf01；入库：sfu01）。</summary>
    public T ReturnValue { get; init; } = default!;
    /// <summary>原始响应报文（解析前）。</summary>
    public string RawResponseXml { get; init; } = string.Empty;
}
```

- [ ] **Step 3: 请求模型**。每类给一个 `// ToXmlField` 构造说明（Task 4 builder 用反射按属性名读值）；为免除反射对 private 可见性的坑，模型用 `public` 属性。**属性名 = ERP Field name**：

`CreateFqcDataRequest`：`FQCNO`、`MfgOrderNo`、`InspectType`、`NG_Flag`、`InspectDate`、`InspectTime`、`InspectSampleQTY`、`OKQTY`、`InspectResult`、`InspectEmpNO`、`OtherReason`、`InspectHour`、`ConfirmEmpNO`（全 `string`，可空默认 `string.Empty`，中文注释标"空格=空串"）。

`WoStockinDetail`：`SEQ`、`FQCNO`、`MfgOrderNo`、`StorageZoneCode`、`BatchNo`、`sfv06`、`QTY`、`ProductID`、`Remark`。

`CreateWoStockinRequest`：单头 `InStockType`、`InStockDate`、`dept`、`EmpNO`、`Remark` + `public List<WoStockinDetail> Details { get; } = new();`

- [ ] **Step 4: 验证**：build → succeeded。
- [ ] **Step 5: Commit**（`feat(erp): 网关请求/返回/异常类型`）

---

### Task 4: 报文构造器 + SOAP 客户端

**Files:**
- Create: `Scutum.Erp/Internal/DigiwinPayloadBuilder.cs`
- Create: `Scutum.Erp/IDigiwinGatewayClient.cs`
- Create: `Scutum.Erp/DigiwinGatewayClient.cs`

**Interfaces:**
- Consumes: Task 2 Options、Task 3 模型/异常/结果
- Produces:
  - `public interface IDigiwinGatewayClient`
  - `public sealed class DigiwinGatewayClient : IDigiwinGatewayClient`
  - `internal static class DigiwinPayloadBuilder`（纯函数便于测试）

方法签名：

```csharp
public interface IDigiwinGatewayClient
{
    Task<DigiwinCallResult<string>> CreateFqcDataAsync(CreateFqcDataRequest request, CancellationToken ct = default);
    Task<DigiwinCallResult<string>> CreateWoStockinAsync(CreateWoStockinRequest request, CancellationToken ct = default);
}
```

`DigiwinPayloadBuilder`：

```csharp
internal static class DigiwinPayloadBuilder
{
    // 请求模型 → <Request> 文档 XDocument
    internal static XDocument BuildRequestDocument(DigiwinTiptopOptions options, CreateFqcDataRequest request);
    internal static XDocument BuildRequestDocument(DigiwinTiptopOptions options, CreateWoStockinRequest request);
    // 外层 SOAP Envelope（request 文档字符串包 CDATA）
    internal static XDocument BuildEnvelope(string actionName, XDocument requestDocument);
    // 响应外层 SOAP → 内层 <Response> XDocument；解析失败抛 DigiwinGatewayException
    internal static XDocument ExtractInnerResponse(string soapResponse, string actionName);
}
```

- [ ] **Step 1: 反射式 `Field` 序列化核心**（builder 内部私有方法）

```csharp
private static XElement BuildField(string name, string value) =>
    new XElement("Field", new XAttribute("name", name), new XAttribute("value", value ?? string.Empty));

private static void AppendFields<T>(XElement record, T source)
{
    foreach (var prop in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
    {
        var v = prop.GetValue(source) as string;
        record.Add(BuildField(prop.Name, v ?? string.Empty));
    }
}
```

> 要求：模型属性名必须与 ERP `Field name` 完全一致，且**全部为 `string`**（含 `dept`、`sfv06` 等小写/含数字名，C# 允许）。

- [ ] **Step 2: `BuildRequestDocument`（FQC / 完工入库）**。`<Access>` 段固定（值为 Options），`<RequestContent><Parameter/><Document><RecordSet id='1'><Master name='qcf_file'><Record>…</Record></Master></RecordSet></Document></RequestContent>`；完工入库在 `<RecordSet>` 内加 `<Detail name='sfv_file'>`，每个 `Details` 元素产出一个 `<Record>`（含 `SEQ`）。`qcf_file`/`sfu_file`/`sfv_file` 常量分别定义。

- [ ] **Step 3: `BuildEnvelope` + `ExtractInnerResponse`**

Envelope：

```csharp
var ns = XNamespace.Get("http://www.dsc.com.tw/tiptop/TIPTOPServiceGateWay");
var soap = XNamespace.Get("http://schemas.xmlsoap.org/soap/envelope/");
var doc = new XDocument(
    new XElement(soap + "Envelope",
        new XAttribute(XNamespace.Xmlns + "soapenv", soap),
        new XAttribute(XNamespace.Xmlns + "tip", ns),
        new XElement(soap + "Header"),
        new XElement(soap + "Body",
            new XElement(ns + actionName,
                new XElement(ns + "request", new XCData(requestDoc.ToString(SaveOptions.DisableFormatting)))))));
```

响应提取：`XDocument.Parse(soapResponse)` → `Descendants()` 中 `Name.LocalName == "response"` 的首个元素 `.Value` → `XDocument.Parse(inner)`。找不到 `response`/内层 Parse 失败 → 抛 `DigiwinGatewayException`（含原文截断，防敏感）。

- [ ] **Step 4: 响应 → `DigiwinCallResult<string>`**（parser，内部 `ParseInnerResponse(XDocument inner, string fieldName, string raw)`）

`local-name == "Status"` 取 `code/sqlcode/description`；`code == "0"` 时继续在 `Descendants()` 中找 `Field[@name=fieldName]` 的 `value`（`qcf01`/`sfu01`）；取值非空 → Success。code≠0 或取不到 → Fail。同时记录 raw。

- [ ] **Step 5: `DigiwinGatewayClient`**

- 构造注入 `DigiwinTiptopOptions`，自持一个 `HttpClient`（`Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds)`）；`Url` 空 → 抛 `InvalidOperationException`。
- 两个公开方法 → 统一私有 `SendAsync<TReq>(action, buildDoc, returnField, ct)`：builder 组装 → `StringContent(doc, UTF8, "text/xml")` → `PostAsync` → 非 2xx 抛异常 → `ExtractInnerResponse` → `ParseInnerResponse`。
- 命名空间常量：`Ns = "http://www.dsc.com.tw/tiptop/TIPTOPServiceGateWay"`；`SoapEnvNs = "http://schemas.xmlsoap.org/soap/envelope/"`。
- 注释说明：文档未给 `SOAPAction`，客户端不设置（多数网关兼容；联调如有要求再加）。
- `DigiwinGatewayException` 包装 `HttpRequestException`/`TaskCanceledException`（超时），message 含 action。

- [ ] **Step 6: 验证**：`dotnet build Scutum.Erp` → succeeded。
- [ ] **Step 7: Commit**（`feat(erp): SOAP 报文构造与网关客户端`）

---

### Task 5: DI 注册 + Api 接入

**Files:**
- Create: `Scutum.Erp/ServiceCollectionExtensions.cs`
- Modify: `Scutum.Api/Scutum.Api.csproj`
- Modify: `Scutum.Api/Startup.cs`

**Interfaces:**
- Consumes: Task 2/4
- Produces: `public static class ServiceCollectionExtensions { public static IServiceCollection AddScutumErp(this IServiceCollection services, IConfiguration configuration) }`

- [ ] **Step 1: `ServiceCollectionExtensions.cs`**

```csharp
public static IServiceCollection AddScutumErp(this IServiceCollection services, IConfiguration configuration)
{
    var options = configuration.GetDigiwinTiptopOptions();
    if (string.IsNullOrWhiteSpace(options.Url))
        return services; // 未配置网关地址不注册
    services.AddSingleton(options);
    services.AddSingleton<IDigiwinGatewayClient, DigiwinGatewayClient>();
    return services;
}
```

- [ ] **Step 2: Api 工程引用**：`Scutum.Api/Scutum.Api.csproj` 的 ItemGroup 加 `<ProjectReference Include="..\Scutum.Erp\Scutum.Erp.csproj" />`。
- [ ] **Step 3: `Startup.cs`**：`services.AddScutumAdapterDb(_Configuration);` 后加 `services.AddScutumErp(_Configuration);`（补 `using Scutum.Erp;`）。
- [ ] **Step 4: 验证**：`dotnet build Scutum.Api/Scutum.Api.csproj` → succeeded。
- [ ] **Step 5: Commit**（`feat(erp): DI 注册并接入 Api`）

---

### Task 6: 单元测试

**Files:**
- Create: `Scutum.Erp.Tests/Scutum.Erp.Tests.csproj`
- Create: `Scutum.Erp.Tests/TestSamples.cs`
- Create: `Scutum.Erp.Tests/DigiwinPayloadBuilderTests.cs`
- Create: `Scutum.Erp.Tests/DigiwinResponseParserTests.cs`
- Modify: `Directory.Packages.props`（xunit 三件套版本）
- Modify: `Scutum2.DECA.Backend.sln`

**Interfaces:**
- Consumes: `Scutum.Erp`（internal 可见：csproj 加 `<InternalsVisibleTo Include="Scutum.Erp.Tests" />`，或对 builder 断言走公开 client——采用前者，builder/parser 与 client 的 internal 静态方法需要可见）

- [ ] **Step 1: csproj**（xunit 模板 + ProjectReference `Scutum.Erp`；net8.0；`<IsPackable>false</IsPackable>`）
- [ ] **Step 2: Directory.Packages.props** 补版本：

```xml
<PackageVersion Include="Microsoft.NET.Test.Sdk" Version="17.11.1" />
<PackageVersion Include="xunit" Version="2.9.2" />
<PackageVersion Include="xunit.runner.visualstudio" Version="2.8.2" />
```

- [ ] **Step 3: `dotnet sln` 加入测试工程**；`Scutum.Erp/Scutum.Erp.csproj` 加 `<ItemGroup><InternalsVisibleTo Include="Scutum.Erp.Tests" /></ItemGroup>`。
- [ ] **Step 4: `TestSamples.cs`**：把 spec §2 中 FQC 成功响应（`aqc-040` 失败）与完工入库成功/失败（`asf-675`）四段报文保存为 `const string`（双引号转义），名称：`FqcSuccessSoap`、`FqcRejectSoap`、`StockinSuccessSoap`、`StockinRejectSoap`。
- [ ] **Step 5: `DigiwinPayloadBuilderTests.cs`**（`[Fact]`）
  - 完工入库 Envelope 生成：含 `tip:CreateWOStockinDataRequest`、CDATA、`<Master name='sfu_file'>`、`<Detail name='sfv_file'>`、Field `SEQ=1`/`FQCNO`/`QTY` 等；
  - FQC Envelope 含 `qcf_file` 与 `MfgOrderNo` Field。
- [ ] **Step 6: `DigiwinResponseParserTests.cs`**（调用 internal parser，绕过 HTTP）
  - FQC 成功 → `Success=true`、`Code="0"`、`ReturnValue="HWBA..."`；
  - FQC 拒绝 → `Success=false`、`Code="aqc-040"`、Description 含"送验量"；
  - 完工入库成功/`asf-675` 拒绝同理；
  - 畸形响应抛 `DigiwinGatewayException`。
- [ ] **Step 7: 验证**：`dotnet test Scutum.Erp.Tests/Scutum.Erp.Tests.csproj` → 全绿。
- [ ] **Step 8: Commit**（`test(erp): 报文构造与响应解析用例`）

---

### Task 7: 全量验证与收尾提交

**Files:** —（无代码改动）

- [ ] **Step 1:** `dotnet build Scutum2.DECA.Backend.sln` → succeeded
- [ ] **Step 2:** `dotnet test Scutum.Erp.Tests/Scutum.Erp.Tests.csproj` → 全绿
- [ ] **Step 3:** 更新 spec 状态 `设计中 → 已实现`（一行），提交

```powershell
git commit -am "feat(erp): 鼎捷 TIPTOPServiceGateWay 客户端封装完成"
```

---

## Self-Review 记录（计划阶段）

- **Spec 覆盖**：§4 类型设计（Options/Keys/模型/Result/Exception）→ T2/T3；§5 组装解析 → T4；§6/§7 配置与 DI → T2/T5；§8 测试 → T6；Api 接入 → T5。无遗漏。
- **一致性问题**：ErpSettingsExtensions 用 `GetSection(Section).Bind` 依赖属性名与键尾段一致；已显式在 T2 要求实现时验证，避免静默读空。
- **依赖**：IDigiwinGatewayClient 依赖 `CancellationToken`（BCL），接口无 DI 语义泄漏。

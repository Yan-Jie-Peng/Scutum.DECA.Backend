using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using Scutum.Erp.Models;

namespace Scutum.Erp.Internal;

/// <summary>
/// 鼎捷 TIPTOPServiceGateWay 报文构造与响应解析（纯函数，便于单元测试）。
/// </summary>
internal static class DigiwinPayloadBuilder
{
    /// <summary>业务命名空间。</summary>
    public const string Ns = "http://www.dsc.com.tw/tiptop/TIPTOPServiceGateWay";

    /// <summary>SOAP 信封命名空间。</summary>
    public const string SoapEnvNs = "http://schemas.xmlsoap.org/soap/envelope/";

    /// <summary>
    /// 构造 FQC（CreateFQCDataRequest）请求 <c>&lt;Request&gt;</c> 文档。
    /// </summary>
    public static XDocument BuildRequestDocument(DigiwinTiptopOptions options, CreateFqcDataRequest request)
    {
        var root = BuildRequestRoot(options);
        var document = RootDocument(root) ?? throw new DigiwinGatewayException("请求文档构造失败：缺少 Document 节点。");
        var recordSet = NewRecordSet();
        var record = new XElement("Record");
        AppendStringFields(record, request);
        recordSet.Add(new XElement("Master", new XAttribute("name", "qcf_file"), record));
        document.Add(recordSet);
        return new XDocument(root);
    }

    /// <summary>
    /// 构造完工入库（CreateWOStockinDataRequest）请求 <c>&lt;Request&gt;</c> 文档：
    /// 单头 sfu_file + 明细 sfv_file（明细每条明细行为一个 Record，含 SEQ）。
    /// </summary>
    public static XDocument BuildRequestDocument(DigiwinTiptopOptions options, CreateWoStockinRequest request)
    {
        var root = BuildRequestRoot(options);
        var document = RootDocument(root) ?? throw new DigiwinGatewayException("请求文档构造失败：缺少 Document 节点。");
        var recordSet = NewRecordSet();

        var masterRecord = new XElement("Record");
        AppendStringFields(masterRecord, request);
        recordSet.Add(new XElement("Master", new XAttribute("name", "sfu_file"), masterRecord));

        var detail = new XElement("Detail", new XAttribute("name", "sfv_file"));
        foreach (var line in request.Details)
        {
            var lineRecord = new XElement("Record");
            AppendStringFields(lineRecord, line);
            detail.Add(lineRecord);
        }
        recordSet.Add(detail);

        document.Add(recordSet);
        return new XDocument(root);
    }

    /// <summary>
    /// 把 <c>&lt;Request&gt;</c> 文档包成 SOAP 信封（业务内容置于 CDATA）。
    /// </summary>
    public static XDocument BuildEnvelope(string actionName, XDocument requestDocument)
    {
        var soap = XNamespace.Get(SoapEnvNs);
        var ns = XNamespace.Get(Ns);
        var requestXml = requestDocument.ToString(SaveOptions.DisableFormatting);

        return new XDocument(
            new XElement(soap + "Envelope",
                new XAttribute(XNamespace.Xmlns + "soapenv", soap),
                new XAttribute(XNamespace.Xmlns + "tip", ns),
                new XElement(soap + "Header"),
                new XElement(soap + "Body",
                    new XElement(ns + actionName,
                        new XElement(ns + "request", new XCData(requestXml))))));
    }

    /// <summary>
    /// 从 SOAP 响应中提取内层 <c>&lt;Response&gt;</c> 文档。
    /// 定位 local-name 为 response 的首个元素，取其文本（CDATA）再解析。
    /// </summary>
    /// <exception cref="DigiwinGatewayException">无法定位 response 或内层非合法 XML。</exception>
    public static XDocument ExtractInnerResponse(string soapResponse, string actionName)
    {
        try
        {
            var soapDoc = XDocument.Parse(soapResponse);
            var responseNode = soapDoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "response");
            if (responseNode == null)
                throw new DigiwinGatewayException($"{actionName} 响应中未找到 response 节点。");

            var innerXml = responseNode.Value;
            if (string.IsNullOrWhiteSpace(innerXml))
                throw new DigiwinGatewayException($"{actionName} 响应 response 节点内容为空。");

            return XDocument.Parse(innerXml);
        }
        catch (DigiwinGatewayException)
        {
            throw;
        }
        catch (XmlException ex)
        {
            throw new DigiwinGatewayException($"{actionName} 响应报文不是合法 XML：{ex.Message}", ex);
        }
    }

    /// <summary>
    /// 解析内层 <c>&lt;Response&gt;</c>：Status.code == "0" 且取到 returnField 值视为成功。
    /// </summary>
    public static DigiwinCallResult<string> ParseResponse(XDocument inner, string returnField, string rawResponseXml)
    {
        var status = inner.Descendants().FirstOrDefault(e => e.Name.LocalName == "Status");
        var code = (string?)status?.Attribute("code") ?? string.Empty;
        var sqlCode = (string?)status?.Attribute("sqlcode") ?? string.Empty;
        var description = (string?)status?.Attribute("description") ?? string.Empty;

        if (code == "0")
        {
            var field = inner.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "Field" && (string?)e.Attribute("name") == returnField);
            var value = (string?)field?.Attribute("value");
            if (!string.IsNullOrWhiteSpace(value))
            {
                return new DigiwinCallResult<string>
                {
                    Success = true,
                    Code = code,
                    SqlCode = sqlCode,
                    Description = description,
                    ReturnValue = value,
                    RawResponseXml = rawResponseXml
                };
            }

            description = string.IsNullOrEmpty(description)
                ? $"code=0 但未取到返回字段 {returnField}。"
                : description;
        }

        return new DigiwinCallResult<string>
        {
            Success = false,
            Code = code,
            SqlCode = sqlCode,
            Description = description,
            ReturnValue = string.Empty,
            RawResponseXml = rawResponseXml
        };
    }

    private static XElement BuildRequestRoot(DigiwinTiptopOptions options)
    {
        var root = new XElement("Request",
            new XElement("Access",
                new XElement("Authentication",
                    new XAttribute("user", options.User ?? string.Empty),
                    new XAttribute("password", options.Password ?? string.Empty)),
                new XElement("Connection",
                    new XAttribute("application", options.Application ?? string.Empty),
                    new XAttribute("source", options.Source ?? string.Empty)),
                new XElement("Organization",
                    new XAttribute("name", options.Organization ?? string.Empty)),
                new XElement("Locale",
                    new XAttribute("language", options.Locale ?? string.Empty))),
            new XElement("RequestContent",
                new XElement("Parameter"),
                new XElement("Document")));
        return root;
    }

    private static XElement? RootDocument(XElement root) =>
        root.Element("RequestContent")?.Element("Document");

    private static XElement NewRecordSet() =>
        new("RecordSet", new XAttribute("id", "1"));

    /// <summary>
    /// 把源对象的 string 类型公开属性按声明顺序追加为 <c>&lt;Field name value&gt;</c>。
    /// 属性名即 Field name；空字符串原样写出（与文档"空格=空值"写法一致）。
    /// </summary>
    private static void AppendStringFields(XElement record, object source)
    {
        var props = source.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType == typeof(string))
            .OrderBy(p => p.MetadataToken);

        foreach (var prop in props)
        {
            var value = prop.GetValue(source) as string ?? string.Empty;
            record.Add(new XElement("Field",
                new XAttribute("name", prop.Name),
                new XAttribute("value", value)));
        }
    }
}

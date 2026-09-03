using System.Xml.Linq;
using Scutum.Erp.Internal;
using Scutum.Erp.Models;
using Xunit;

namespace Scutum.Erp.Tests;

/// <summary>
/// 报文构造断言：以接口文档报文结构为基线。
/// </summary>
public class DigiwinPayloadBuilderTests
{
    private static DigiwinTiptopOptions TestOptions() => new()
    {
        Url = "http://erp.test/ws",
        User = "00036",
        Password = string.Empty,
        Application = "CRM",
        Source = "192.168.1.14",
        Organization = "SH01",
        Locale = "zh_cn",
        TimeoutSeconds = 30
    };

    private static string BodyRequestXml(XDocument envelope, string actionName)
    {
        var ns = XNamespace.Get(DigiwinPayloadBuilder.Ns);
        var soap = XNamespace.Get(DigiwinPayloadBuilder.SoapEnvNs);
        var requestNode = envelope
            .Element(soap + "Envelope")!
            .Element(soap + "Body")!
            .Element(ns + actionName)!
            .Element(ns + "request")!;
        return requestNode.Value; // CDATA 解包后的 <Request> 文本
    }

    [Fact]
    public void FqcEnvelope_ShouldContainRequestMethodAndCData()
    {
        var request = new CreateFqcDataRequest
        {
            FQCNO = "HWBA",
            MfgOrderNo = "HV1A-230222093",
            InspectType = "N",
            NG_Flag = "N",
            InspectDate = "2026/08/30",
            InspectTime = "21:20",
            InspectSampleQTY = "1000",
            OKQTY = "1000",
            InspectResult = "1",
            InspectEmpNO = "55452",
            OtherReason = " ",
            InspectHour = "8",
            ConfirmEmpNO = " "
        };

        var requestDoc = DigiwinPayloadBuilder.BuildRequestDocument(TestOptions(), request);
        var envelope = DigiwinPayloadBuilder.BuildEnvelope("CreateFQCDataRequest", requestDoc);
        var requestXml = BodyRequestXml(envelope, "CreateFQCDataRequest");

        Assert.Contains("qcf_file", requestXml);
        Assert.Contains("name=\"MfgOrderNo\" value=\"HV1A-230222093\"", requestXml);
        Assert.Contains("name=\"InspectSampleQTY\" value=\"1000\"", requestXml);
        Assert.Contains("Authentication user=\"00036\" password=\"\"", requestXml);
        Assert.Contains("Organization name=\"SH01\"", requestXml);

        // 外层信封命名空间与方法名
        var ns = XNamespace.Get(DigiwinPayloadBuilder.Ns);
        var soap = XNamespace.Get(DigiwinPayloadBuilder.SoapEnvNs);
        Assert.NotNull(envelope.Element(soap + "Envelope")!.Element(soap + "Body")!.Element(ns + "CreateFQCDataRequest"));
    }

    [Fact]
    public void StockinEnvelope_ShouldContainMasterDetailAndFields()
    {
        var request = new CreateWoStockinRequest
        {
            InStockType = "HWAA",
            InStockDate = "2026/08/31",
            dept = "10000000",
            EmpNO = "00036",
            Remark = "成品入库"
        };
        request.Details.Add(new WoStockinDetail
        {
            SEQ = "1",
            FQCNO = "HWBA-260830001",
            MfgOrderNo = "HV1A-230222093",
            StorageZoneCode = "S1C",
            BatchNo = "B20260831-01",
            sfv06 = " ",
            QTY = "100",
            ProductID = " ",
            Remark = "测试品"
        });

        var requestDoc = DigiwinPayloadBuilder.BuildRequestDocument(TestOptions(), request);
        var envelope = DigiwinPayloadBuilder.BuildEnvelope("CreateWOStockinDataRequest", requestDoc);
        var requestXml = BodyRequestXml(envelope, "CreateWOStockinDataRequest");

        Assert.Contains("name=\"sfu_file\"", requestXml);
        Assert.Contains("name=\"sfv_file\"", requestXml);
        Assert.Contains("name=\"InStockType\" value=\"HWAA\"", requestXml);
        Assert.Contains("name=\"SEQ\" value=\"1\"", requestXml);
        Assert.Contains("name=\"StorageZoneCode\" value=\"S1C\"", requestXml);
        Assert.Contains("name=\"QTY\" value=\"100\"", requestXml);
        Assert.Contains("name=\"BatchNo\" value=\"B20260831-01\"", requestXml);
    }

    [Fact]
    public void StockinRequest_ShouldEmitDetailRecordPerLine()
    {
        var request = new CreateWoStockinRequest
        {
            InStockType = "HWAA",
            InStockDate = "2026/08/31",
            dept = "10000000",
            EmpNO = "00036",
            Remark = "成品入库"
        };
        request.Details.Add(new WoStockinDetail { SEQ = "1", QTY = "50", FQCNO = "FQC-1" });
        request.Details.Add(new WoStockinDetail { SEQ = "2", QTY = "50", FQCNO = "FQC-2" });

        var requestDoc = DigiwinPayloadBuilder.BuildRequestDocument(TestOptions(), request);
        var root = requestDoc.Root!;
        var nsNone = XNamespace.None;

        var detail = root
            .Element(nsNone + "RequestContent")!
            .Element(nsNone + "Document")!
            .Element(nsNone + "RecordSet")!
            .Element(nsNone + "Detail")!;
        Assert.Equal(2, detail.Elements(nsNone + "Record").Count());

        var seqs = detail.Elements(nsNone + "Record")
            .Select(r => r.Elements(nsNone + "Field").First(f => (string)f.Attribute("name")! == "SEQ")!.Attribute("value")!.Value)
            .ToList();
        Assert.Equal(new[] { "1", "2" }, seqs);
    }
}

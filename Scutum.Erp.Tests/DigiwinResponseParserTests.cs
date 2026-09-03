using Scutum.Erp.Internal;
using Xunit;

namespace Scutum.Erp.Tests;

/// <summary>
/// 响应解析断言：成功/业务拒绝（文档 code 判定规则）与畸形报文。
/// </summary>
public class DigiwinResponseParserTests
{
    [Fact]
    public void FqcSuccess_ShouldReturnTrueAndSingleNo()
    {
        var inner = DigiwinPayloadBuilder.ExtractInnerResponse(TestSamples.FqcSuccessSoap, "CreateFQCDataRequest");
        var result = DigiwinPayloadBuilder.ParseResponse(inner, "qcf01", TestSamples.FqcSuccessSoap);

        Assert.True(result.Success);
        Assert.Equal("0", result.Code);
        Assert.Equal("HWBA-260830001", result.ReturnValue);
        Assert.NotNull(result.RawResponseXml);
    }

    [Fact]
    public void FqcReject_ShouldReturnFalseWithDescription()
    {
        var inner = DigiwinPayloadBuilder.ExtractInnerResponse(TestSamples.FqcRejectSoap, "CreateFQCDataRequest");
        var result = DigiwinPayloadBuilder.ParseResponse(inner, "qcf01", TestSamples.FqcRejectSoap);

        Assert.False(result.Success);
        Assert.Equal("aqc-040", result.Code);
        Assert.Contains("送验量", result.Description);
        Assert.Equal(string.Empty, result.ReturnValue);
    }

    [Fact]
    public void StockinSuccess_ShouldReturnTrueAndSingleNo()
    {
        var inner = DigiwinPayloadBuilder.ExtractInnerResponse(TestSamples.StockinSuccessSoap, "CreateWOStockinDataRequest");
        var result = DigiwinPayloadBuilder.ParseResponse(inner, "sfu01", TestSamples.StockinSuccessSoap);

        Assert.True(result.Success);
        Assert.Equal("0", result.Code);
        Assert.Equal("HWBA2608310001", result.ReturnValue);
    }

    [Fact]
    public void StockinReject_ShouldReturnFalseWithDescription()
    {
        var inner = DigiwinPayloadBuilder.ExtractInnerResponse(TestSamples.StockinRejectSoap, "CreateWOStockinDataRequest");
        var result = DigiwinPayloadBuilder.ParseResponse(inner, "sfu01", TestSamples.StockinRejectSoap);

        Assert.False(result.Success);
        Assert.Equal("asf-675", result.Code);
        Assert.Contains("入库数量", result.Description);
    }

    [Fact]
    public void CodeZeroWithoutReturnField_ShouldBeFailure()
    {
        const string soap =
            "<x:Envelope xmlns:x=\"http://schemas.xmlsoap.org/soap/envelope/\"><x:Body>" +
            "<r:Response xmlns:r=\"http://www.dsc.com.tw/tiptop/TIPTOPServiceGateWay\">" +
            "<r:response><![CDATA[<Response><Execution><Status code=\"0\" sqlcode=\"0\" description=\"\"/>" +
            "</Execution><ResponseContent><Parameter><Record>" +
            "<Field name=\"other\" value=\"x\"/></Record></Parameter><Document/>" +
            "</ResponseContent></Response>]]></r:response></r:Response></x:Body></x:Envelope>";

        var inner = DigiwinPayloadBuilder.ExtractInnerResponse(soap, "Any");
        var result = DigiwinPayloadBuilder.ParseResponse(inner, "sfu01", soap);

        Assert.False(result.Success);
        Assert.Equal("0", result.Code);
    }

    [Fact]
    public void MalformedResponse_ShouldThrowGatewayException()
    {
        Assert.Throws<DigiwinGatewayException>(() =>
            DigiwinPayloadBuilder.ExtractInnerResponse("not xml at all", "Any"));
    }

    [Fact]
    public void ResponseWithoutResponseNode_ShouldThrowGatewayException()
    {
        const string soap =
            "<x:Envelope xmlns:x=\"http://schemas.xmlsoap.org/soap/envelope/\"><x:Body><x:Fault/></x:Body></x:Envelope>";

        Assert.Throws<DigiwinGatewayException>(() =>
            DigiwinPayloadBuilder.ExtractInnerResponse(soap, "Any"));
    }
}

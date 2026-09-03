namespace Scutum.Erp.Tests;

/// <summary>
/// 文档示例/衍生的响应报文样例（外层 SOAP，response 内容为 CDATA）。
/// 成功样例依文档判定规则构造：Status.code="0" 且 Record.Field 带单号。
/// </summary>
internal static class TestSamples
{
    /// <summary>FQC 成功：code=0，返回 qcf01。</summary>
    public const string FqcSuccessSoap =
        "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
        "<SOAP-ENV:Body>" +
        "<fjs1:CreateFQCDataResponse xmlns:fjs1=\"http://www.dsc.com.tw/tiptop/TIPTOPServiceGateWay\">" +
        "<fjs1:response><![CDATA[<Response><Execution>" +
        "<Status code=\"0\" sqlcode=\"0\" description=\"\"/>" +
        "</Execution><ResponseContent><Parameter><Record>" +
        "<Field name=\"qcf01\" value=\"HWBA-260830001\"/>" +
        "</Record></Parameter><Document/></ResponseContent></Response>]]>" +
        "</fjs1:response></fjs1:CreateFQCDataResponse>" +
        "</SOAP-ENV:Body></SOAP-ENV:Envelope>";

    /// <summary>FQC 业务拒绝：文档原文 code=aqc-040。</summary>
    public const string FqcRejectSoap =
        "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
        "<SOAP-ENV:Body>" +
        "<fjs1:CreateFQCDataResponse xmlns:fjs1=\"http://www.dsc.com.tw/tiptop/TIPTOPServiceGateWay\">" +
        "<fjs1:response><![CDATA[<Response><Execution>" +
        "<Status code=\"aqc-040\" sqlcode=\"aqc-040\" description=\"工单送验量合计大於工单生产数量 !\"/>" +
        "</Execution><ResponseContent><Parameter><Record>" +
        "<Field name=\"qcf01\" value=\"\"/>" +
        "</Record></Parameter><Document/></ResponseContent></Response>]]>" +
        "</fjs1:response></fjs1:CreateFQCDataResponse>" +
        "</SOAP-ENV:Body></SOAP-ENV:Envelope>";

    /// <summary>完工入库成功：code=0，返回 sfu01。</summary>
    public const string StockinSuccessSoap =
        "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
        "<SOAP-ENV:Body>" +
        "<fjs1:CreateWOStockinDataResponse xmlns:fjs1=\"http://www.dsc.com.tw/tiptop/TIPTOPServiceGateWay\">" +
        "<fjs1:response><![CDATA[<Response><Execution>" +
        "<Status code=\"0\" sqlcode=\"0\" description=\"\"/>" +
        "</Execution><ResponseContent><Parameter><Record>" +
        "<Field name=\"sfu01\" value=\"HWBA2608310001\"/>" +
        "</Record></Parameter><Document/></ResponseContent></Response>]]>" +
        "</fjs1:response></fjs1:CreateWOStockinDataResponse>" +
        "</SOAP-ENV:Body></SOAP-ENV:Envelope>";

    /// <summary>完工入库业务拒绝：文档原文 code=asf-675。</summary>
    public const string StockinRejectSoap =
        "<SOAP-ENV:Envelope xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
        "<SOAP-ENV:Body>" +
        "<fjs1:CreateWOStockinDataResponse xmlns:fjs1=\"http://www.dsc.com.tw/tiptop/TIPTOPServiceGateWay\">" +
        "<fjs1:response><![CDATA[<Response><Execution>" +
        "<Status code=\"asf-675\" sqlcode=\"0\" description=\"入库数量大于可入库数量!\"/>" +
        "</Execution><ResponseContent><Parameter><Record>" +
        "<Field name=\"sfu01\" value=\"\"/>" +
        "</Record></Parameter><Document/></ResponseContent></Response>]]>" +
        "</fjs1:response></fjs1:CreateWOStockinDataResponse>" +
        "</SOAP-ENV:Body></SOAP-ENV:Envelope>";
}

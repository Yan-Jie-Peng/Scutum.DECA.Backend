namespace Scutum.Erp;

/// <summary>
/// 调用鼎捷网关时的传输/协议异常（网络、超时、HTTP 非成功、报文不可解析）。
/// ERP 业务拒绝（Status.code != "0"）不抛本异常，走 <see cref="DigiwinCallResult{T}"/>。
/// </summary>
public class DigiwinGatewayException : Exception
{
    public DigiwinGatewayException(string message) : base(message)
    {
    }

    public DigiwinGatewayException(string message, Exception inner) : base(message, inner)
    {
    }
}

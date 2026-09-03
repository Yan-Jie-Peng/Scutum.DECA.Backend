using System.Text;
using System.Xml.Linq;
using Scutum.Erp.Internal;
using Scutum.Erp.Models;

namespace Scutum.Erp;

/// <summary>
/// 鼎捷 TIPTOPServiceGateWay 的 HTTP SOAP 客户端实现。
/// 单个方法一次调用即同步应答；传输层错误抛 <see cref="DigiwinGatewayException"/>，
/// ERP 业务拒绝（Status.code != "0"）返回 <see cref="DigiwinCallResult{T}"/> 且 <see cref="DigiwinCallResult{T}.Success"/> 为 false。
/// </summary>
public sealed class DigiwinGatewayClient : IDigiwinGatewayClient
{
    private const string FqcAction = "CreateFQCDataRequest";
    private const string StockinAction = "CreateWOStockinDataRequest";
    private const string FqcReturnField = "qcf01";
    private const string StockinReturnField = "sfu01";

    private readonly DigiwinTiptopOptions _options;
    private readonly HttpClient _http;

    public DigiwinGatewayClient(DigiwinTiptopOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));

        var timeoutSeconds = options.TimeoutSeconds > 0 ? options.TimeoutSeconds : 30;
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(timeoutSeconds) };
    }

    /// <inheritdoc />
    public Task<DigiwinCallResult<string>> CreateFqcDataAsync(CreateFqcDataRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SendAsync(FqcAction, () => DigiwinPayloadBuilder.BuildRequestDocument(_options, request), FqcReturnField, cancellationToken);
    }

    /// <inheritdoc />
    public Task<DigiwinCallResult<string>> CreateWoStockinAsync(CreateWoStockinRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SendAsync(StockinAction, () => DigiwinPayloadBuilder.BuildRequestDocument(_options, request), StockinReturnField, cancellationToken);
    }

    private async Task<DigiwinCallResult<string>> SendAsync(
        string actionName,
        Func<XDocument> buildRequestDocument,
        string returnField,
        CancellationToken cancellationToken)
    {
        // 未配置网关地址时允许注入，调用时给出明确提示（避免 Controller 依赖未注册导致整体不可用）
        if (string.IsNullOrWhiteSpace(_options.Url))
            throw new DigiwinGatewayException($"未配置鼎捷网关地址（{ErpSettingsKeys.DigiwinTiptopUrl}），无法调用 {actionName}。");

        XDocument envelope;
        try
        {
            var requestDocument = buildRequestDocument();
            envelope = DigiwinPayloadBuilder.BuildEnvelope(actionName, requestDocument);
        }
        catch (Exception ex) when (ex is not DigiwinGatewayException)
        {
            throw new DigiwinGatewayException($"{actionName} 请求报文组装失败：{ex.Message}", ex);
        }

        string soapText;
        using (var content = new StringContent(envelope.ToString(SaveOptions.DisableFormatting), Encoding.UTF8, "text/xml"))
        {
            try
            {
                using var response = await _http.PostAsync(_options.Url!, content, cancellationToken).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                    throw new DigiwinGatewayException($"{actionName} HTTP 返回非成功：{(int)response.StatusCode} {response.ReasonPhrase}");

                soapText = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                // HttpClient.Timeout 触发（调用方未取消）
                throw new DigiwinGatewayException($"{actionName} 调用超时（{_http.Timeout.TotalSeconds:0}s）。", ex);
            }
            catch (OperationCanceledException)
            {
                // 调用方取消：原样上抛，不包装
                throw;
            }
            catch (HttpRequestException ex)
            {
                throw new DigiwinGatewayException($"{actionName} 网络请求失败：{ex.Message}", ex);
            }
        }

        var inner = DigiwinPayloadBuilder.ExtractInnerResponse(soapText, actionName);
        return DigiwinPayloadBuilder.ParseResponse(inner, returnField, soapText);
    }
}

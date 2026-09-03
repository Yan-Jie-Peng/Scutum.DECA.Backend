using Scutum.Erp.Models;

namespace Scutum.Erp;

/// <summary>
/// 鼎捷 TIPTOPServiceGateWay WebService 客户端。
/// </summary>
public interface IDigiwinGatewayClient
{
    /// <summary>
    /// 推送 FQC 单头（CreateFQCDataRequest）；成功时 <see cref="DigiwinCallResult{T}.ReturnValue"/> 为 ERP FQC 单号（qcf01）。
    /// </summary>
    Task<DigiwinCallResult<string>> CreateFqcDataAsync(CreateFqcDataRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// 完工入库（CreateWOStockinDataRequest）；成功时 <see cref="DigiwinCallResult{T}.ReturnValue"/> 为 ERP 入库单号（sfu01）。
    /// </summary>
    Task<DigiwinCallResult<string>> CreateWoStockinAsync(CreateWoStockinRequest request, CancellationToken cancellationToken = default);
}

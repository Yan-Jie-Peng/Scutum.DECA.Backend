using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 质检管理服务接口：SIP、InspOrder
    /// </summary>
    public interface IQualityMgmtService
    {
        #region 枚举

        List<EnumEntry<InspItemType, int>> GetInspItemTypeList();

        List<EnumEntry<InspValueType, int>> GetInspValueTypeList();

        List<EnumEntry<InspDefectSeverity, int>> GetInspDefectSeverityList();

        List<EnumEntry<InspDefectCategory, int>> GetInspDefectCategoryList();

        List<EnumEntry<SipType, int>> GetSipTypeList();

        List<EnumEntry<InspType, int>> GetInspTypeList();

        List<EnumEntry<SipSamplingMethod, int>> GetSamplingMethodList();

        List<EnumEntry<SamplingIntervalType, int>> GetSamplingIntervalTypeList();

        List<EnumEntry<InspOrderStatus, int>> GetInspOrderStatusList();

        #endregion

        #region 不良原因 InspDefect

        void CreateInspDefect(InspDefectDto entity);

        void UpdateInspDefect(InspDefectDto entity);

        void DeleteInspDefectById(int id);

        InspDefectDto GetInspDefectById(int id);

        QueryResult<InspDefectDto> GetInspDefectList(QueryCondition queryCondition);

        #endregion

        #region 检测项目 InspItem

        void CreateInspItem(InspItemDto entity);

        void UpdateInspItem(InspItemDto entity);

        void DeleteInspItemById(int id);

        InspItemDto GetInspItemById(int id);

        QueryResult<InspItemDto> GetInspItemList(QueryCondition queryCondition);

        #endregion

        #region 质检规程 Sip

        int CreateSip(SipDto entity);

        void UpdateSip(SipDto entity);

        void DeleteSipById(int id);

        void ApproveSip(int id, int userId);

        void UnApproveSip(int id, int userId);

        SipDto GetSipById(int id);

        QueryResult<SipDto> GetSipList(QueryCondition queryCondition);

        #endregion

        #region 质检单 InspOrder

        int CreateInspOrder(InspOrderDto entity);

        void UpdateInspOrder(InspOrderDto entity);

        void DeleteInspOrderById(int id);

        void StartInspOrder(int id, int userId);

        void SaveInspOrder(InspOrderDto entity);

        void SubmitInspOrder(int id, int userId);

        void UnSubmitInspOrder(int id, int userId);

        void ReviewInspOrder(int id, int userId);

        void CloseInspOrder(int id, int userId);

        InspOrderDto GetInspOrderById(int id);

        QueryResult<InspOrderDto> GetInspOrderList(QueryCondition queryCondition);

        #endregion
    }
}

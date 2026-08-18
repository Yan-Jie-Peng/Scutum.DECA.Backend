using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 工装管理：类型与实例维护、InjectionMold 扩展、仓储出入库、上下模记录。
    /// 工艺工装需求见 IProcessMgmtService；工单工装分配见 IOrderMgmtService。
    /// </summary>
    public interface IToolingMgmtService
    {
        #region 枚举

        List<EnumEntry<ToolingStockBizType, int>> GetToolingStockBizTypeList();

        List<EnumEntry<ToolingSetupType, int>> GetToolingSetupTypeList();

        List<EnumEntry<InjectionMoldType, int>> GetInjectionMoldTypeList();

        #endregion

        #region ToolingType

        /// <summary>
        /// 创建工装类型；<see cref="ToolingTypeDto.HasStorage"/> 为 true 时须在 <see cref="ToolingTypeDto.StorageZones"/> 中指定库区。
        /// </summary>
        int CreateToolingType(ToolingTypeDto entity);

        /// <summary>
        /// 更新工装类型；同步维护 <see cref="ToolingTypeDto.StorageZones"/>。
        /// </summary>
        void UpdateToolingType(ToolingTypeDto entity);

        void DeleteToolingTypeByID(int id);

        ToolingTypeDto GetToolingTypeByID(int id);

        QueryResult<ToolingTypeDto> GetToolingTypeList(QueryCondition queryCondition);

        #endregion

        #region Tooling

        void CreateToolingList(List<ToolingDto> entities);

        int CreateTooling(ToolingDto entity);

        void UpdateTooling(ToolingDto entity);

        void DeleteToolingByID(int id);

        ToolingDto GetToolingByID(int id);

        ToolingDto GetToolingByCode(string code);

        QueryResult<ToolingDto> GetToolingList(QueryCondition queryCondition);

        #endregion

        #region ToolingSetupRecord

        int StartToolingSetup(ToolingSetupRecordDto entity);

        void EndToolingSetup(int id, int userId);

        ToolingSetupRecordDto GetToolingSetupRecordByID(int id);

        QueryResult<ToolingSetupRecordDto> GetToolingSetupRecordList(QueryCondition queryCondition);

        #endregion

        #region 工装仓储

        /// <summary>
        /// 工装入库（仅 HasStorage 类型；联动现存量）。
        /// </summary>
        void InboundTooling(ToolingStockRecordDto entity);

        /// <summary>
        /// 工装出库（仅 HasStorage 类型；联动现存量）。
        /// </summary>
        void OutboundTooling(ToolingStockRecordDto entity);

        ToolingStockRecordDto GetToolingStockRecordByID(int id);

        QueryResult<ToolingStockRecordDto> GetToolingStockRecordList(QueryCondition queryCondition);

        QueryResult<ToolingCurrentStockDto> GetToolingCurrentStock(QueryCondition queryCondition);

        #endregion
    }
}

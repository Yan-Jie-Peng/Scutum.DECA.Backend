using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    public interface IDigitalEntityService
    {
        #region DigitalEntity

        /// <summary>
        /// 获取数字化设备类型列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        QueryResult<DigitalEntityTypeDto> GetDigitalEntityTypeList(QueryCondition queryCondition);

        /// <summary>
        /// 数字化设备参数模板框架
        /// </summary>
        /// <param name="digitalEntityTypeId"></param>
        /// <returns></returns>
        List<DigitalEntityParamTypeDto> GetDigitalEntityParamTmplStructureByType(int digitalEntityTypeId);

        /// <summary>
        /// 数字化设备参数模板
        /// </summary>
        /// <param name="digitalEntityTypeId"></param>
        /// <returns></returns>
        List<DigitalEntityParamTmplDto> GeDigitalEntityParamTmplByType(int digitalEntityTypeId);

        /// <summary>
        /// 保存数字化设备参数
        /// </summary>
        /// <param name="digitalEntityId"></param>
        /// <param name="digitalEntityParamItems"></param>
        void SaveDigitalEntityParamItem(int digitalEntityId, List<DigitalEntityParamItemDto> digitalEntityParamItems);

        /// <summary>
        /// 数字化设备参数
        /// </summary>
        /// <param name="digitalEntityId"></param>
        /// <returns></returns>
        List<DigitalEntityParamItemDto> GetDigitalEntityParamItemByDigitalEntity(int digitalEntityId);

        List<DigitalEntityParamItemDto> GetDigitalEntityParamItemByParamType(int digitalEntityId, int digitalEntityParamTypeId);

        #endregion

        #region Prop

        void CreateProp(PropDto entity);

        void UpdateProp(PropDto entity);

        void DeletePropById(int id);

        PropDto GetPropById(int id);

        QueryResult<PropDto> GetPropList(QueryCondition queryCondition);

        #endregion

        #region Param

        void CreateParam(ParamDto entity);

        void UpdateParam(ParamDto entity);

        void DeleteParamById(int id);

        ParamDto GetParamById(int id);

        QueryResult<ParamDto> GetParamList(QueryCondition queryCondition);

        #endregion
    }
}

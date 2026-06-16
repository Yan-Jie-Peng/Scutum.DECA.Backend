using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// DigitalEntity接口
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "DigitalEntity")]
    public class DigitalEntityController : ControllerBase
    {
        private IDigitalEntityService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public DigitalEntityController(IDigitalEntityService service)
        {
            _Service = service;
        }

        #region DigitalEntity

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<DigitalEntityTypeDto>> GetDigitalEntityTypeList(QueryCondition queryCondition)
        {
            var result = _Service.GetDigitalEntityTypeList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<List<DigitalEntityParamTypeDto>> GetDigitalEntityParamTmplStructureByType(int digitalEntityTypeId)
        {
            var result = _Service.GetDigitalEntityParamTmplStructureByType(digitalEntityTypeId);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<List<DigitalEntityParamTmplDto>> GeDigitalEntityParamTmplByType(int digitalEntityTypeId)
        {
            var result = _Service.GeDigitalEntityParamTmplByType(digitalEntityTypeId);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveDigitalEntityParamItem(int digitalEntityId, List<DigitalEntityParamItemDto> digitalEntityParamItems)
        {
            _Service.SaveDigitalEntityParamItem(digitalEntityId, digitalEntityParamItems);
            return ExecResult.Success();
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<List<DigitalEntityParamItemDto>> GetDigitalEntityParamItemByDigitalEntity(int digitalEntityId)
        {
            var result = _Service.GetDigitalEntityParamItemByDigitalEntity(digitalEntityId);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<List<DigitalEntityParamItemDto>> GetDigitalEntityParamItemByParamType(int digitalEntityId, int digitalParamEntityTypeId)
        {
            var result = _Service.GetDigitalEntityParamItemByParamType(digitalEntityId, digitalParamEntityTypeId);
            return ExecResult.Success(result);
        }

        #endregion

        #region Prop

        /// <summary>
        /// ����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateProp(PropDto entity)
        {
            _Service.CreateProp(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// �޸�
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateProp(PropDto entity)
        {
            _Service.UpdateProp(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����IDɾ��
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeletePropById(int id)
        {
            _Service.DeletePropById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����ID��ѯ
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<PropDto> GetPropById(int id)
        {
            var result = _Service.GetPropById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ������ѯ
        /// </summary>
        /// <param name="queryCondition">���ˡ����򡢷�ҳ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<PropDto>> GetPropList(QueryCondition queryCondition)
        {
            var result = _Service.GetPropList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Param

        /// <summary>
        /// ����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateParam(ParamDto entity)
        {
            _Service.CreateParam(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// �޸�
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateParam(ParamDto entity)
        {
            _Service.UpdateParam(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����IDɾ��
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteParamById(int id)
        {
            _Service.DeleteParamById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����ID��ѯ
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<ParamDto> GetParamById(int id)
        {
            var result = _Service.GetParamById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ������ѯ
        /// </summary>
        /// <param name="queryCondition">���ˡ����򡢷�ҳ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<ParamDto>> GetParamList(QueryCondition queryCondition)
        {
            var result = _Service.GetParamList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion
    }
}

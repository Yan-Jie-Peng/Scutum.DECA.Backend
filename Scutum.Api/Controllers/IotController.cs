using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// ChannelType、Channel接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Iot")]
    public class IotController : ControllerBase
    {
        private readonly IIotService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public IotController(IIotService service)
        {
            _Service = service;
        }

        #region 枚举

        /// <summary>
        /// 查询ChannelType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.ChannelType, int>>> GetChannelTypeList()
        {
            var result = _Service.GetChannelTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询ScanType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.ScanType, int>>> GetScanTypeList()
        {
            var result = _Service.GetScanTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询Parity列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.Parity, int>>> GetParityList()
        {
            var result = _Service.GetParityList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询CommPortocol列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.CommPortocol, int>>> GetCommPortocolList()
        {
            var result = _Service.GetCommPortocolList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询DeviceType列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<DeviceTypeDto>> GetDeviceTypeList(QueryCondition queryCondition)
        {
            var result = _Service.GetDeviceTypeList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询SecurityMode列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.SecurityMode, int>>> GetSecurityModeList()
        {
            var result = _Service.GetSecurityModeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询AuthMode列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.AuthMode, int>>> GetAuthModeList()
        {
            var result = _Service.GetAuthModeList();
            return ExecResult.Success(result);
        }

        #endregion

        #region Channel

        /// <summary>
        /// 创建Channel
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateChannel(ChannelDto entity)
        {
            _Service.CreateChannel(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑Channel
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateChannel(ChannelDto entity)
        {
            _Service.UpdateChannel(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除Channel
        /// </summary>
        /// <param name="id">ͨ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult DeleteChannelById(int id)
        {
            _Service.DeleteChannelByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询Channel
        /// </summary>
        /// <param name="id">ͨ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<ChannelDto> GetChannelById(int id)
        {
            var result = _Service.GetChannelByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询Channel列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<ChannelDto>> GetChannelList(QueryCondition queryCondition)
        {
            var result = _Service.GetChannelList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Device

        /// <summary>
        /// 创建Device
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateDevice(DeviceDto entity)
        {
            _Service.CreateDevice(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑Device
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateDevice(DeviceDto entity)
        {
            _Service.UpdateDevice(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除Device
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult DeleteDeviceById(int id)
        {
            _Service.DeleteDeviceByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 停用Device
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DisableDevice(int id)
        {
            _Service.DisableDevice(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 启用Device
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult EnableDevice(int id)
        {
            _Service.EnableDevice(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询Device
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<DeviceDto> GetDeviceById(int id)
        {
            var result = _Service.GetDeviceByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询Device列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<DeviceDto>> GetDeviceList(QueryCondition queryCondition)
        {
            var result = _Service.GetDeviceList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region DeviceTagTmpl

        /// <summary>
        /// 创建DeviceTagTmpl
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateDeviceTagTmpl(DeviceTagTmplDto entity)
        {
            _Service.CreateDeviceTagTmpl(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑DeviceTagTmpl
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateDeviceTagTmpl(DeviceTagTmplDto entity)
        {
            _Service.UpdateDeviceTagTmpl(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除DeviceTagTmpl
        /// </summary>
        /// <param name="id">ͨ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult DeleteDeviceTagTmplById(int id)
        {
            _Service.DeleteDeviceTagTmplByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询DeviceTagTmpl
        /// </summary>
        /// <param name="id">ͨ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<DeviceTagTmplDto> GetDeviceTagTmplById(int id)
        {
            var result = _Service.GetDeviceTagTmplByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询DeviceTagTmpl列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<DeviceTagTmplDto>> GetDeviceTagTmplList(QueryCondition queryCondition)
        {
            var result = _Service.GetDeviceTagTmplList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Tag

        /// <summary>
        /// 查询TagType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.TagType, int>>> GetTagTypeList()
        {
            var result = _Service.GetTagTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询WorkCenterType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.CalcMethod, int>>> GetCalcMethodList()
        {
            var result = _Service.GetCalcMethodList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询WorkCenterType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.UploadMethod, int>>> GetUploadMethodList()
        {
            var result = _Service.GetUploadMethodList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateTag(TagDto entity)
        {
            _Service.CreateTag(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateTagList(List<TagDto> entities)
        {
            _Service.CreateTagList(entities);
            return ExecResult.Success();
        }

        /// <summary>
        /// �޸�
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateTag(TagDto entity)
        {
            _Service.UpdateTag(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����IDɾ��
        /// </summary>
        /// <param name="id">��λID</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult DeleteTagById(int id)
        {
            _Service.DeleteTagByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����ID��ѯ
        /// </summary>
        /// <param name="id">��λID</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<TagDto> GetTagById(int id)
        {
            var result = _Service.GetTagByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ������ѯ
        /// </summary>
        /// <param name="queryCondition">���ˡ����򡢷�ҳ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<TagDto>> GetTagList(QueryCondition queryCondition)
        {
            var result = _Service.GetTagList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据DeviceID获取点位最新值
        /// </summary>
        /// <param name="deviceId">通讯设备ID</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetNewestTagList(int deviceId)
        {
            if (IIoT.DataPool.Instance.NewestTagList != null)
            {
                var result = IIoT.DataPool.Instance.NewestTagList
                    .Where(m => m.DeviceId == deviceId)
                    .OrderBy(m => m.TagName)
                    .Select(m => new
                    {
                        m.TagId,
                        m.TagName,
                        m.TagFullName,
                        m.Status,
                        m.RealtimeValue,
                        Time = m.LastUpdateTime
                    })
                    .ToList();

                return ExecResult.Success((object)result);
            }
            else
            {
                return ExecResult.Success();
            }
        }

        #endregion
    }
}

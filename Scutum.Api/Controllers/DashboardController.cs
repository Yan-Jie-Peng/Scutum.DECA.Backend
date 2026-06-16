using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// DashboardCard、Dashboard、SubtitleType、Subtitle接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public DashboardController(IDashboardService service)
        {
            _Service = service;
        }

        #region Dashboard

        /// <summary>
        /// 创建Dashboard
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateDashboard(DashboardDto entity)
        {
            _Service.CreateDashboard(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑Dashboard
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateDashboard(DashboardDto entity)
        {
            _Service.UpdateDashboard(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除Dashboard
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteDashboardById(int id)
        {
            _Service.DeleteDashboardById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询Dashboard
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<DashboardDto> GetDashboardById(int id)
        {
            var result = _Service.GetDashboardById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询Dashboard列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<DashboardDto>> GetDashboardList(QueryCondition queryCondition)
        {
            var result = _Service.GetDashboardList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询DashboardCard列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<DashboardCardDto>> GetDashboardCardList(QueryCondition queryCondition)
        {
            var result = _Service.GetDashboardCardList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region SubtitleType

        /// <summary>
        /// 创建SubtitleType
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateSubtitleType(SubtitleTypeDto entity)
        {
            _Service.CreateSubtitleType(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑SubtitleType
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateSubtitleType(SubtitleTypeDto entity)
        {
            _Service.UpdateSubtitleType(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除SubtitleType
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteSubtitleTypeById(int id)
        {
            _Service.DeleteSubtitleTypeById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询SubtitleType
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<SubtitleTypeDto> GetSubtitleTypeById(int id)
        {
            var result = _Service.GetSubtitleTypeById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询SubtitleType列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<SubtitleTypeDto>> GetSubtitleTypeList(QueryCondition queryCondition)
        {
            var result = _Service.GetSubtitleTypeList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Subtitle

        /// <summary>
        /// 创建Subtitle
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateSubtitle(SubtitleDto entity)
        {
            _Service.CreateSubtitle(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑Subtitle
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateSubtitle(SubtitleDto entity)
        {
            _Service.UpdateSubtitle(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除Subtitle
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteSubtitleById(int id)
        {
            _Service.DeleteSubtitleById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询Subtitle
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<SubtitleDto> GetSubtitleById(int id)
        {
            var result = _Service.GetSubtitleById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询Subtitle列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<SubtitleDto>> GetSubtitleList(QueryCondition queryCondition)
        {
            var result = _Service.GetSubtitleList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion
    }
}

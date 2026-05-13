using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// EqClass、Eq、EqParam接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "MaintMgmt")]
    public class MaintMgmtController : ControllerBase
    {
        private readonly IMaintMgmtService _Service;
        private readonly IHttpContextAccessor _ContextAccessor;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        /// <param name="contextAccessor"></param>
        public MaintMgmtController(IMaintMgmtService service, IHttpContextAccessor contextAccessor)
        {
            _Service = service;
            _ContextAccessor = contextAccessor;
        }



        /// <summary>
        /// 查询EqStatus列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetEqStatusList()
        {
            var result = _Service.GetEqStatusList();
            return ExecResult.Success(result);
        }

        #region EqClass

        /// <summary>
        /// 创建EqClass
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateEqClass(EqClassDto entity)
        {
            _Service.CreateEqClass(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑EqClass
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateEqClass(EqClassDto entity)
        {
            _Service.UpdateEqClass(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除EqClass
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteEqClassById(int id)
        {
            _Service.DeleteEqClassByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询EqClass
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetEqClassById(int id)
        {
            var result = _Service.GetEqClassByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询EqClass列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetEqClassList(QueryCondition queryCondition)
        {
            var result = _Service.GetEqClassList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        


    }
}

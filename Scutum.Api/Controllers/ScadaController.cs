using System;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// ScadaService
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Scada")]
    public class ScadaController : ControllerBase
    {
        private readonly IScadaService _Service;

        public ScadaController(IScadaService service)
        {
            _Service = service;
        }

        /// <summary>
        /// ����
        /// </summary>
        /// <Scada name="entity"></Scada>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateFrame(FrameDto entity)
        {
            _Service.CreateFrame(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// �޸�
        /// </summary>
        /// <Scada name="entity"></Scada>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateFrame(FrameDto entity)
        {
            _Service.UpdateFrame(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����IDɾ��
        /// </summary>
        /// <Scada name="id"></Scada>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteFrameById(int id)
        {
            _Service.DeleteFrameById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����ID��ѯ
        /// </summary>
        /// <Scada name="id"></Scada>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetFrameById(int id)
        {
            var result = _Service.GetFrameById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ������ѯ
        /// </summary>
        /// <Scada name="paginationFilter">���ˡ����򡢷�ҳ</Scada>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetFrameList(QueryCondition queryCondition)
        {
            var result = _Service.GetFrameList(queryCondition);
            return ExecResult.Success(result);
        }
    }
}

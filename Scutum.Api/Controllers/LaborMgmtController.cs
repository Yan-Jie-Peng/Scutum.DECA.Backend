using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 产线排班、开班、结班
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "LaborMgmt")]
    public class LaborMgmtController : ControllerBase
    {
        private readonly ILaborMgmtService _Service;

        public LaborMgmtController(ILaborMgmtService service)
        {
            _Service = service;
        }

        #region LineShiftSchedule

        [HttpPost]
        public ExecResult CreateLineShiftSchedule(LineShiftScheduleDto entity)
        {
            _Service.CreateLineShiftSchedule(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateLineShiftSchedule(LineShiftScheduleDto entity)
        {
            _Service.UpdateLineShiftSchedule(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteLineShiftScheduleById(int id)
        {
            _Service.DeleteLineShiftScheduleByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<LineShiftScheduleDto> GetLineShiftScheduleById(int id)
        {
            var result = _Service.GetLineShiftScheduleByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<LineShiftScheduleDto>> GetLineShiftScheduleList(QueryCondition queryCondition)
        {
            var result = _Service.GetLineShiftScheduleList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpGet]
        public ExecResult<List<EnumEntry<LineShiftRunStatus, int>>> GetLineShiftRunStatusList()
        {
            var result = _Service.GetLineShiftRunStatusList();
            return ExecResult.Success(result);
        }

        #endregion

        #region LineStartRecord

        [HttpPost]
        public ExecResult<int> StartLine(LineStartRecordDto entity)
        {
            var id = _Service.StartLine(entity);
            return ExecResult.Success(id);
        }

        [HttpPost]
        public ExecResult CreateLineStartRecord(LineStartRecordDto entity)
        {
            _Service.CreateLineStartRecord(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateLineStartRecord(LineStartRecordDto entity)
        {
            _Service.UpdateLineStartRecord(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteLineStartRecordById(int id)
        {
            _Service.DeleteLineStartRecordByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<LineStartRecordDto> GetLineStartRecordById(int id)
        {
            var result = _Service.GetLineStartRecordByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<LineStartRecordDto>> GetLineStartRecordList(QueryCondition queryCondition)
        {
            var result = _Service.GetLineStartRecordList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpGet]
        public ExecResult<LineStartRecordDto> GetActiveLineStartByArea(int areaId, int workShiftId)
        {
            var result = _Service.GetActiveLineStartByArea(areaId, workShiftId);
            return ExecResult.Success(result);
        }

        #endregion

        #region LineEndRecord

        [HttpPost]
        public ExecResult<int> EndLine(LineEndRecordDto entity)
        {
            var id = _Service.EndLine(entity);
            return ExecResult.Success(id);
        }

        [HttpPost]
        public ExecResult CreateLineEndRecord(LineEndRecordDto entity)
        {
            _Service.CreateLineEndRecord(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateLineEndRecord(LineEndRecordDto entity)
        {
            _Service.UpdateLineEndRecord(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteLineEndRecordById(int id)
        {
            _Service.DeleteLineEndRecordByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<LineEndRecordDto> GetLineEndRecordById(int id)
        {
            var result = _Service.GetLineEndRecordByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<LineEndRecordDto>> GetLineEndRecordList(QueryCondition queryCondition)
        {
            var result = _Service.GetLineEndRecordList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion
    }
}

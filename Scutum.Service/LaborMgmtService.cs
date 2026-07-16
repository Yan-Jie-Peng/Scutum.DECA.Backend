using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class LaborMgmtService : ILaborMgmtService
    {
        private readonly ScutumContext _DbContext;

        public LaborMgmtService(ScutumContext context)
        {
            _DbContext = context;
        }

        #region LineShiftSchedule

        public void CreateLineShiftSchedule(LineShiftScheduleDto entity)
        {
            if (!_DbContext.Area.Any(a => a.AreaId == entity.AreaId))
                throw new BusinessException("所选区域不存在，请检查。");

            if (!_DbContext.WorkShift.Any(a => a.WorkShiftId == entity.WorkShiftId))
                throw new BusinessException("所选班次不存在，请检查。");

            if (!_DbContext.WorkGroup.Any(a => a.WorkGroupId == entity.WorkGroupId))
                throw new BusinessException("所选班组不存在，请检查。");

            if (entity.CreatedBy != 0 && !_DbContext.User.Any(a => a.UserId == entity.CreatedBy))
                throw new BusinessException("创建人不存在，请检查。");

            var scheduleDate = DateOnly.FromDateTime(entity.ScheduleDate.Date);
            if (_DbContext.LineShiftSchedule.Any(m =>
                    m.AreaId == entity.AreaId &&
                    m.WorkShiftId == entity.WorkShiftId &&
                    m.ScheduleDate == scheduleDate))
            {
                throw new BusinessException("同一区域、班次、日期的排班已存在，请检查。");
            }

            var model = new LineShiftSchedule
            {
                AreaId = entity.AreaId,
                WorkShiftId = entity.WorkShiftId,
                WorkGroupId = entity.WorkGroupId,
                LaborCount = entity.LaborCount,
                ScheduleDate = scheduleDate,
                CreatedAt = entity.CreatedAt == default ? DateTime.Now : entity.CreatedAt,
                CreatedBy = entity.CreatedBy
            };
            _DbContext.LineShiftSchedule.Add(model);
            _DbContext.SaveChanges();
        }

        public void UpdateLineShiftSchedule(LineShiftScheduleDto entity)
        {
            var model = _DbContext.LineShiftSchedule.Find(entity.Id)
                ?? throw new BusinessException("当前排班记录不存在，请检查。");

            if (!_DbContext.Area.Any(a => a.AreaId == entity.AreaId))
                throw new BusinessException("所选区域不存在，请检查。");

            if (!_DbContext.WorkShift.Any(a => a.WorkShiftId == entity.WorkShiftId))
                throw new BusinessException("所选班次不存在，请检查。");

            if (!_DbContext.WorkGroup.Any(a => a.WorkGroupId == entity.WorkGroupId))
                throw new BusinessException("所选班组不存在，请检查。");

            if (entity.CreatedBy != 0 && !_DbContext.User.Any(a => a.UserId == entity.CreatedBy))
                throw new BusinessException("创建人不存在，请检查。");

            var scheduleDate = DateOnly.FromDateTime(entity.ScheduleDate.Date);
            if (_DbContext.LineShiftSchedule.Any(m =>
                    m.AreaId == entity.AreaId &&
                    m.WorkShiftId == entity.WorkShiftId &&
                    m.ScheduleDate == scheduleDate &&
                    m.Id != entity.Id))
            {
                throw new BusinessException("同一区域、班次、日期的排班已存在，请检查。");
            }

            model.AreaId = entity.AreaId;
            model.WorkShiftId = entity.WorkShiftId;
            model.WorkGroupId = entity.WorkGroupId;
            model.LaborCount = entity.LaborCount;
            model.ScheduleDate = scheduleDate;
            model.CreatedBy = entity.CreatedBy;
            _DbContext.SaveChanges();
        }

        public void DeleteLineShiftScheduleByID(int id)
        {
            var model = _DbContext.LineShiftSchedule.Find(id)
                ?? throw new BusinessException("当前排班记录不存在，请检查。");

            if (_DbContext.LineStartRecord.Any(m => m.ScheduleId == id))
                throw new BusinessException("当前排班已被开班记录引用，无法删除。");

            _DbContext.LineShiftSchedule.Remove(model);
            _DbContext.SaveChanges();
        }

        public LineShiftScheduleDto GetLineShiftScheduleByID(int id)
        {
            return QueryLineShiftSchedule().Where(a => a.Id == id).FirstOrDefault()
                ?? throw new BusinessException("当前排班记录不存在，请检查。");
        }

        public QueryResult<LineShiftScheduleDto> GetLineShiftScheduleList(QueryCondition queryCondition)
        {
            return QueryLineShiftSchedule().ToQueryResultByCondition(queryCondition);
        }

        public List<EnumEntry<LineShiftRunStatus, int>> GetLineShiftRunStatusList()
        {
            return EnumHelper.ConvertEnumToEntryList<LineShiftRunStatus, int>();
        }

        private IQueryable<LineShiftScheduleDto> QueryLineShiftSchedule()
        {
            return from a in _DbContext.LineShiftSchedule.AsNoTracking()
                   join area in _DbContext.Area.AsNoTracking() on a.AreaId equals area.AreaId
                   join shift in _DbContext.WorkShift.AsNoTracking() on a.WorkShiftId equals shift.WorkShiftId
                   join groupItem in _DbContext.WorkGroup.AsNoTracking() on a.WorkGroupId equals groupItem.WorkGroupId
                   join user in _DbContext.User.AsNoTracking() on a.CreatedBy equals user.UserId into userGroup
                   from user in userGroup.DefaultIfEmpty()
                   let startRecordId =
                       _DbContext.LineStartRecord
                           .Where(s => s.ScheduleId == a.Id && !_DbContext.LineEndRecord.Any(e => e.StartRecordId == s.Id))
                           .OrderByDescending(s => s.StartAt)
                           .Select(s => (int?)s.Id)
                           .FirstOrDefault()
                       ?? _DbContext.LineStartRecord
                           .Where(s => s.ScheduleId == a.Id && _DbContext.LineEndRecord.Any(e => e.StartRecordId == s.Id))
                           .OrderByDescending(s => s.StartAt)
                           .Select(s => (int?)s.Id)
                           .FirstOrDefault()
                   join start in _DbContext.LineStartRecord.AsNoTracking() on startRecordId equals (int?)start.Id into startGroup
                   from start in startGroup.DefaultIfEmpty()
                   join startUser in _DbContext.User.AsNoTracking() on start.LeaderUserId equals startUser.UserId into startUserGroup
                   from startUser in startUserGroup.DefaultIfEmpty()
                   join endRec in _DbContext.LineEndRecord.AsNoTracking() on start.Id equals endRec.StartRecordId into endGroup
                   from endRec in endGroup.DefaultIfEmpty()
                   join endUser in _DbContext.User.AsNoTracking() on endRec.LeaderUserId equals endUser.UserId into endUserGroup
                   from endUser in endUserGroup.DefaultIfEmpty()
                   select new LineShiftScheduleDto
                   {
                       Id = a.Id,
                       AreaId = a.AreaId,
                       WorkShiftId = a.WorkShiftId,
                       WorkGroupId = a.WorkGroupId,
                       LaborCount = a.LaborCount,
                       ScheduleDate = a.ScheduleDate.ToDateTime(TimeOnly.MinValue),
                       CreatedAt = a.CreatedAt,
                       CreatedBy = a.CreatedBy,
                       AreaCode = area.AreaCode,
                       AreaName = area.AreaName,
                       WorkShiftCode = shift.WorkShiftCode,
                       WorkShiftName = shift.WorkShiftName,
                       WorkGroupCode = groupItem.WorkGroupCode,
                       WorkGroupName = groupItem.WorkGroupName,
                       CreatedByUserName = user != null ? user.UserName : "",
                       ShiftRunStatus = startRecordId == null
                           ? (int)LineShiftRunStatus.NotStarted
                           : endRec == null
                               ? (int)LineShiftRunStatus.InProgress
                               : (int)LineShiftRunStatus.Ended,
                       StartRecordId = start != null ? start.Id : 0,
                       EndRecordId = endRec != null ? endRec.Id : 0,
                       StartAt = start != null ? start.StartAt : default,
                       StartLeaderUserId = start != null ? start.LeaderUserId : 0,
                       StartLeaderUserCode = startUser != null ? startUser.UserCode : "",
                       StartLeaderUserName = startUser != null ? startUser.UserName : "",
                       EndAt = endRec != null ? endRec.EndAt : default,
                       EndLeaderUserId = endRec != null ? endRec.LeaderUserId : 0,
                       EndLeaderUserCode = endUser != null ? endUser.UserCode : "",
                       EndLeaderUserName = endUser != null ? endUser.UserName : ""
                   };
        }

        #endregion

        #region LineStartRecord

        public int StartLine(LineStartRecordDto entity)
        {
            return CreateLineStartRecordInternal(entity);
        }

        public void CreateLineStartRecord(LineStartRecordDto entity)
        {
            CreateLineStartRecordInternal(entity);
        }

        public void UpdateLineStartRecord(LineStartRecordDto entity)
        {
            var model = _DbContext.LineStartRecord.Find(entity.Id)
                ?? throw new BusinessException("当前开班记录不存在，请检查。");

            if (_DbContext.LineEndRecord.Any(m => m.StartRecordId == entity.Id))
                throw new BusinessException("当前开班记录已结班，无法修改。");

            if (entity.ScheduleId <= 0)
                throw new BusinessException("请选择关联的排班记录，请检查。");

            if (!_DbContext.Area.Any(a => a.AreaId == entity.AreaId))
                throw new BusinessException("所选区域不存在，请检查。");

            if (!_DbContext.WorkShift.Any(a => a.WorkShiftId == entity.WorkShiftId))
                throw new BusinessException("所选班次不存在，请检查。");

            if (!_DbContext.User.Any(a => a.UserId == entity.LeaderUserId))
                throw new BusinessException("线长用户不存在，请检查。");

            var schedule = _DbContext.LineShiftSchedule.Find(entity.ScheduleId)
                ?? throw new BusinessException("关联的排班记录不存在，请检查。");

            if (schedule.AreaId != entity.AreaId || schedule.WorkShiftId != entity.WorkShiftId)
                throw new BusinessException("排班记录与区域、班次不匹配，请检查。");

            if (!entity.IsStaffConfirmed || !entity.IsEquipmentOk || !entity.IsMaterialReady)
                throw new BusinessException("人员到岗、设备状态、物料齐套须全部确认后方可开班。");

            var unEndRecord = _DbContext.LineStartRecord.FirstOrDefault(m =>
                     m.AreaId == entity.AreaId &&
                     m.WorkShiftId == entity.WorkShiftId &&
                     m.Id != entity.Id && !_DbContext.LineEndRecord.Any(end => end.StartRecordId == m.Id));
            if (unEndRecord != null)
            {
                throw new BusinessException($"{unEndRecord.Schedule.ScheduleDate}-{unEndRecord.Schedule.WorkShift.WorkShiftName} 未结班");
            }

            model.AreaId = entity.AreaId;
            model.WorkShiftId = entity.WorkShiftId;
            model.ScheduleId = entity.ScheduleId;
            model.LeaderUserId = entity.LeaderUserId;
            model.StartAt = entity.StartAt == default ? model.StartAt : entity.StartAt;
            model.IsStaffConfirmed = entity.IsStaffConfirmed;
            model.IsEquipmentOk = entity.IsEquipmentOk;
            model.IsMaterialReady = entity.IsMaterialReady;
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteLineStartRecordByID(int id)
        {
            var model = _DbContext.LineStartRecord.Find(id)
                ?? throw new BusinessException("当前开班记录不存在，请检查。");

            if (_DbContext.LineEndRecord.Any(m => m.StartRecordId == id))
                throw new BusinessException("当前开班记录已结班，无法删除。");

            _DbContext.LineStartRecord.Remove(model);
            _DbContext.SaveChanges();
        }

        public LineStartRecordDto GetLineStartRecordByID(int id)
        {
            return QueryLineStartRecord().Where(a => a.Id == id).FirstOrDefault()
                ?? throw new BusinessException("当前开班记录不存在，请检查。");
        }

        public QueryResult<LineStartRecordDto> GetLineStartRecordList(QueryCondition queryCondition)
        {
            return QueryLineStartRecord().ToQueryResultByCondition(queryCondition);
        }

        public LineStartRecordDto GetActiveLineStartByArea(int areaId, int workShiftId)
        {
            var openStartIds = from start in _DbContext.LineStartRecord.AsNoTracking()
                               where start.AreaId == areaId && start.WorkShiftId == workShiftId
                               where !_DbContext.LineEndRecord.Any(end => end.StartRecordId == start.Id)
                               orderby start.StartAt descending
                               select start.Id;

            var activeId = openStartIds.FirstOrDefault();
            if (activeId == 0)
                return null;

            return QueryLineStartRecord().FirstOrDefault(a => a.Id == activeId);
        }

        private int CreateLineStartRecordInternal(LineStartRecordDto entity)
        {
            if (entity.ScheduleId <= 0)
                throw new BusinessException("请选择关联的排班记录，请检查。");

            if (!_DbContext.Area.Any(a => a.AreaId == entity.AreaId))
                throw new BusinessException("所选区域不存在，请检查。");

            if (!_DbContext.WorkShift.Any(a => a.WorkShiftId == entity.WorkShiftId))
                throw new BusinessException("所选班次不存在，请检查。");

            if (!_DbContext.User.Any(a => a.UserId == entity.LeaderUserId))
                throw new BusinessException("线长用户不存在，请检查。");

            var schedule = _DbContext.LineShiftSchedule.Find(entity.ScheduleId)
                ?? throw new BusinessException("关联的排班记录不存在，请检查。");

            if (schedule.AreaId != entity.AreaId || schedule.WorkShiftId != entity.WorkShiftId)
                throw new BusinessException("排班记录与区域、班次不匹配，请检查。");

            if (!entity.IsStaffConfirmed || !entity.IsEquipmentOk || !entity.IsMaterialReady)
                throw new BusinessException("人员到岗、设备状态、物料齐套须全部确认后方可开班。");

            var unEndRecord = _DbContext.LineStartRecord.FirstOrDefault(m =>
                     m.AreaId == entity.AreaId &&
                     m.WorkShiftId == entity.WorkShiftId &&
                     m.Id != entity.Id && !_DbContext.LineEndRecord.Any(end => end.StartRecordId == m.Id));
            if (unEndRecord != null)
            {
                throw new BusinessException($"{unEndRecord.Schedule.ScheduleDate}-{unEndRecord.Schedule.WorkShift.WorkShiftName} 未结班");
            }

            var model = new LineStartRecord
            {
                AreaId = entity.AreaId,
                WorkShiftId = entity.WorkShiftId,
                ScheduleId = entity.ScheduleId,
                LeaderUserId = entity.LeaderUserId,
                StartAt = entity.StartAt == default ? DateTime.Now : entity.StartAt,
                IsStaffConfirmed = entity.IsStaffConfirmed,
                IsEquipmentOk = entity.IsEquipmentOk,
                IsMaterialReady = entity.IsMaterialReady,
                Memo = entity.Memo ?? "",
                CreatedAt = entity.CreatedAt == default ? DateTime.Now : entity.CreatedAt
            };
            _DbContext.LineStartRecord.Add(model);
            _DbContext.SaveChanges();
            return model.Id;
        }

        private IQueryable<LineStartRecordDto> QueryLineStartRecord()
        {
            return from a in _DbContext.LineStartRecord.AsNoTracking()
                   join area in _DbContext.Area.AsNoTracking() on a.AreaId equals area.AreaId
                   join shift in _DbContext.WorkShift.AsNoTracking() on a.WorkShiftId equals shift.WorkShiftId
                   join schedule in _DbContext.LineShiftSchedule.AsNoTracking() on a.ScheduleId equals schedule.Id
                   join groupItem in _DbContext.WorkGroup.AsNoTracking() on schedule.WorkGroupId equals groupItem.WorkGroupId
                   join user in _DbContext.User.AsNoTracking() on a.LeaderUserId equals user.UserId into userGroup
                   from user in userGroup.DefaultIfEmpty()
                   select new LineStartRecordDto
                   {
                       Id = a.Id,
                       AreaId = a.AreaId,
                       WorkShiftId = a.WorkShiftId,
                       ScheduleId = a.ScheduleId,
                       LeaderUserId = a.LeaderUserId,
                       StartAt = a.StartAt,
                       IsStaffConfirmed = a.IsStaffConfirmed,
                       IsEquipmentOk = a.IsEquipmentOk,
                       IsMaterialReady = a.IsMaterialReady,
                       Memo = a.Memo,
                       CreatedAt = a.CreatedAt,
                       AreaCode = area.AreaCode,
                       AreaName = area.AreaName,
                       WorkShiftCode = shift.WorkShiftCode,
                       WorkShiftName = shift.WorkShiftName,
                       LeaderUserCode = user != null ? user.UserCode : "",
                       LeaderUserName = user != null ? user.UserName : "",
                       ScheduleDate = schedule.ScheduleDate.ToDateTime(TimeOnly.MinValue),
                       WorkGroupName = groupItem.WorkGroupName
                   };
        }

        #endregion

        #region LineEndRecord

        public int EndLine(LineEndRecordDto entity)
        {
            return CreateLineEndRecordInternal(entity);
        }

        public void CreateLineEndRecord(LineEndRecordDto entity)
        {
            CreateLineEndRecordInternal(entity);
        }

        public void UpdateLineEndRecord(LineEndRecordDto entity)
        {
            var model = _DbContext.LineEndRecord.Find(entity.Id)
                ?? throw new BusinessException("当前结班记录不存在，请检查。");

            if (entity.StartRecordId != model.StartRecordId)
                throw new BusinessException("结班记录不允许变更关联的开班记录。");

            var startRecord = _DbContext.LineStartRecord.Find(model.StartRecordId)
                ?? throw new BusinessException("关联的开班记录不存在，请检查。");

            if (_DbContext.LineEndRecord.Any(m => m.StartRecordId == model.StartRecordId && m.Id != entity.Id))
                throw new BusinessException("当前开班记录已结班，无法重复结班。");

            if (entity.AreaId != startRecord.AreaId || entity.WorkShiftId != startRecord.WorkShiftId)
                throw new BusinessException("结班记录与开班记录的区域、班次不匹配，请检查。");

            if (!_DbContext.User.Any(a => a.UserId == entity.LeaderUserId))
                throw new BusinessException("线长用户不存在，请检查。");

            var endAt = entity.EndAt == default ? DateTime.Now : entity.EndAt;
            if (endAt < startRecord.StartAt)
                throw new BusinessException("结班时间不能早于开班时间，请检查。");

            model.AreaId = entity.AreaId;
            model.WorkShiftId = entity.WorkShiftId;
            model.LeaderUserId = entity.LeaderUserId;
            model.EndAt = entity.EndAt == default ? model.EndAt : entity.EndAt;
            model.ShiftSummary = entity.ShiftSummary ?? "";
            model.IssueNotes = entity.IssueNotes ?? "";
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteLineEndRecordByID(int id)
        {
            var model = _DbContext.LineEndRecord.Find(id)
                ?? throw new BusinessException("当前结班记录不存在，请检查。");

            _DbContext.LineEndRecord.Remove(model);
            _DbContext.SaveChanges();
        }

        public LineEndRecordDto GetLineEndRecordByID(int id)
        {
            return QueryLineEndRecord().Where(a => a.Id == id).FirstOrDefault()
                ?? throw new BusinessException("当前结班记录不存在，请检查。");
        }

        public QueryResult<LineEndRecordDto> GetLineEndRecordList(QueryCondition queryCondition)
        {
            return QueryLineEndRecord().ToQueryResultByCondition(queryCondition);
        }

        private int CreateLineEndRecordInternal(LineEndRecordDto entity)
        {
            if (entity.StartRecordId <= 0)
                throw new BusinessException("请选择关联的开班记录，请检查。");

            var startRecord = _DbContext.LineStartRecord.Find(entity.StartRecordId)
                ?? throw new BusinessException("关联的开班记录不存在，请检查。");

            if (_DbContext.LineEndRecord.Any(m => m.StartRecordId == entity.StartRecordId))
                throw new BusinessException("当前开班记录已结班，无法重复结班。");

            if (entity.AreaId != startRecord.AreaId || entity.WorkShiftId != startRecord.WorkShiftId)
                throw new BusinessException("结班记录与开班记录的区域、班次不匹配，请检查。");

            if (!_DbContext.User.Any(a => a.UserId == entity.LeaderUserId))
                throw new BusinessException("线长用户不存在，请检查。");

            var endAt = entity.EndAt == default ? DateTime.Now : entity.EndAt;
            if (endAt < startRecord.StartAt)
                throw new BusinessException("结班时间不能早于开班时间，请检查。");

            var model = new LineEndRecord
            {
                StartRecordId = entity.StartRecordId,
                AreaId = entity.AreaId,
                WorkShiftId = entity.WorkShiftId,
                LeaderUserId = entity.LeaderUserId,
                EndAt = endAt,
                ShiftSummary = entity.ShiftSummary ?? "",
                IssueNotes = entity.IssueNotes ?? "",
                Memo = entity.Memo ?? "",
                CreatedAt = entity.CreatedAt == default ? DateTime.Now : entity.CreatedAt
            };
            _DbContext.LineEndRecord.Add(model);
            _DbContext.SaveChanges();
            return model.Id;
        }

        private IQueryable<LineEndRecordDto> QueryLineEndRecord()
        {
            return from a in _DbContext.LineEndRecord.AsNoTracking()
                   join start in _DbContext.LineStartRecord.AsNoTracking() on a.StartRecordId equals start.Id
                   join area in _DbContext.Area.AsNoTracking() on a.AreaId equals area.AreaId
                   join shift in _DbContext.WorkShift.AsNoTracking() on a.WorkShiftId equals shift.WorkShiftId
                   join user in _DbContext.User.AsNoTracking() on a.LeaderUserId equals user.UserId into userGroup
                   from user in userGroup.DefaultIfEmpty()
                   select new LineEndRecordDto
                   {
                       Id = a.Id,
                       StartRecordId = a.StartRecordId,
                       AreaId = a.AreaId,
                       WorkShiftId = a.WorkShiftId,
                       LeaderUserId = a.LeaderUserId,
                       EndAt = a.EndAt,
                       ShiftSummary = a.ShiftSummary,
                       IssueNotes = a.IssueNotes,
                       Memo = a.Memo,
                       CreatedAt = a.CreatedAt,
                       AreaCode = area.AreaCode,
                       AreaName = area.AreaName,
                       WorkShiftCode = shift.WorkShiftCode,
                       WorkShiftName = shift.WorkShiftName,
                       LeaderUserCode = user != null ? user.UserCode : "",
                       LeaderUserName = user != null ? user.UserName : "",
                       StartAt = start.StartAt
                   };
        }

        #endregion
    }
}

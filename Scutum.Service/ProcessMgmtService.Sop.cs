using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;

namespace Scutum.Service
{
    public partial class ProcessMgmtService
    {
        #region Sop

        public List<Core.EnumEntry<Core.SopStatus, int>> GetSopStatusList()
        {
            return Core.EnumHelper.ConvertEnumToEntryList<Core.SopStatus, int>();
        }

        public int CreateSop(SopDto entity)
        {
            if (!_DbContext.Inventory.Any(m => m.InventoryId == entity.ProductId))
                throw new BusinessException("当前选择的产品不存在，请检查。");

            if (_DbContext.Sop.Any(p => p.ProductId == entity.ProductId && p.SopVersion == entity.SopVersion))
                throw new BusinessException("当前产品对应的作业规程版本已存在，请检查。");

            using var ts = _DbContext.Database.BeginTransaction();
            var model = new Sop
            {
                ProductId = entity.ProductId,
                SopName = entity.SopName,
                SopStatus = Core.SopStatus.Design.ToInt32(),
                SopVersion = entity.SopVersion,
                Memo = entity.Memo ?? ""
            };
            _DbContext.Sop.Add(model);
            _DbContext.SaveChanges();

            SaveWorkInstructionInternal(model.SopId, entity.WorkInstruction);
            ts.Commit();
            return model.SopId;
        }

        public void UpdateSop(SopDto entity)
        {
            var model = _DbContext.Sop.Find(entity.SopId)
                ?? throw new BusinessException("当前作业规程不存在，请检查。");

            if (model.SopStatus != Core.SopStatus.Design.ToInt32())
                throw new BusinessException("只有设计状态的作业规程才能修改。");

            if (!_DbContext.Inventory.Any(m => m.InventoryId == entity.ProductId))
                throw new BusinessException("当前选择的产品不存在，请检查。");

            if (_DbContext.Sop.Any(p => p.ProductId == entity.ProductId && p.SopVersion == entity.SopVersion && p.SopId != entity.SopId))
                throw new BusinessException("当前产品对应的作业规程版本已存在，请检查。");

            using var ts = _DbContext.Database.BeginTransaction();
            model.ProductId = entity.ProductId;
            model.SopName = entity.SopName;
            model.SopVersion = entity.SopVersion;
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();

            SaveWorkInstructionInternal(model.SopId, entity.WorkInstruction);
            ts.Commit();
        }

        public void CheckSop(int id, int userId)
        {
            var model = _DbContext.Sop.Find(id)
                ?? throw new BusinessException("当前作业规程不存在，请检查。");

            if (model.SopStatus != Core.SopStatus.Design.ToInt32())
                throw new BusinessException("当前作业规程不是设计状态，不可审核。");

            model.SopStatus = Core.SopStatus.Review.ToInt32();
            _DbContext.SaveChanges();
        }

        public void UnCheckSop(int id, int userId)
        {
            var model = _DbContext.Sop.Find(id)
                ?? throw new BusinessException("当前作业规程不存在，请检查。");

            if (model.SopStatus != Core.SopStatus.Review.ToInt32())
                throw new BusinessException("当前作业规程不是审核状态，不可撤审。");

            model.SopStatus = Core.SopStatus.Design.ToInt32();
            _DbContext.SaveChanges();
        }

        public void DeleteSopById(int id)
        {
            var model = _DbContext.Sop.Find(id)
                ?? throw new BusinessException("当前作业规程不存在，请检查。");

            if (model.SopStatus != Core.SopStatus.Design.ToInt32())
                throw new BusinessException("只有设计状态的作业规程才能删除。");

            using var ts = _DbContext.Database.BeginTransaction();
            _DbContext.WorkInstruction.RemoveRange(_DbContext.WorkInstruction.Where(w => w.SopId == id));
            _DbContext.Sop.Remove(model);
            _DbContext.SaveChanges();
            ts.Commit();
        }

        public SopDto GetSopById(int id)
        {
            return QuerySop().FirstOrDefault(s => s.SopId == id)
                ?? throw new BusinessException("当前作业规程不存在，请检查。");
        }

        public QueryResult<SopDto> GetSopList(QueryCondition queryCondition)
        {
            return QuerySop().ToQueryResultByCondition(queryCondition);
        }

        private IQueryable<SopDto> QuerySop()
        {
            return from s in _DbContext.Sop.AsNoTracking()
                   join p in _DbContext.Inventory.AsNoTracking() on s.ProductId equals p.InventoryId
                   select new SopDto
                   {
                       SopId = s.SopId,
                       ProductId = s.ProductId,
                       ProductCode = p.InventoryCode,
                       ProductName = p.InventoryName,
                       SopName = s.SopName,
                       SopStatus = s.SopStatus,
                       SopVersion = s.SopVersion,
                       Memo = s.Memo,
                       WorkInstruction = s.WorkInstruction
                           .OrderBy(w => w.WiSn)
                           .Select(w => new WorkInstructionDto
                           {
                               WiId = w.WiId,
                               SopId = w.SopId,
                               WiType = w.WiType,
                               WiSn = w.WiSn,
                               WiCode = w.WiCode,
                               WiTitle = w.WiTitle,
                               WiContent = w.WiContent,
                               WiFilePath = w.WiFilePath,
                               WiFileUrl = w.WiFileUrl,
                               Memo = w.Memo
                           }).ToList()
                   };
        }

        #endregion

        #region WorkInstruction

        public void CreateWorkInstruction(WorkInstructionDto entity)
        {
            if (entity.SopId <= 0 || !_DbContext.Sop.Any(s => s.SopId == entity.SopId))
                throw new BusinessException("关联的作业规程不存在，请检查。");

            _DbContext.WorkInstruction.Add(new WorkInstruction
            {
                SopId = entity.SopId,
                WiType = entity.WiType,
                WiSn = entity.WiSn,
                WiCode = entity.WiCode,
                WiTitle = entity.WiTitle,
                WiContent = entity.WiContent,
                WiFilePath = entity.WiFilePath,
                WiFileUrl = entity.WiFileUrl,
                Memo = entity.Memo ?? ""
            });
            _DbContext.SaveChanges();
        }

        public void UpdateWorkInstruction(WorkInstructionDto entity)
        {
            var model = _DbContext.WorkInstruction.Find(entity.WiId)
                ?? throw new BusinessException("当前作业指导不存在，请检查。");

            if (entity.SopId <= 0 || !_DbContext.Sop.Any(s => s.SopId == entity.SopId))
                throw new BusinessException("关联的作业规程不存在，请检查。");

            model.SopId = entity.SopId;
            model.WiType = entity.WiType;
            model.WiSn = entity.WiSn;
            model.WiCode = entity.WiCode;
            model.WiTitle = entity.WiTitle;
            model.WiContent = entity.WiContent;
            model.WiFilePath = entity.WiFilePath;
            model.WiFileUrl = entity.WiFileUrl;
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteWorkInstructionById(int id)
        {
            var model = _DbContext.WorkInstruction.Find(id)
                ?? throw new BusinessException("当前作业指导不存在，请检查。");

            _DbContext.WorkInstruction.Remove(model);
            _DbContext.SaveChanges();
        }

        public WorkInstructionDto GetWorkInstructionById(int id)
        {
            return QueryWorkInstruction().FirstOrDefault(w => w.WiId == id)
                ?? throw new BusinessException("作业指导不存在，请检查。");
        }

        public QueryResult<WorkInstructionDto> GetWorkInstructionList(QueryCondition queryCondition)
        {
            return QueryWorkInstruction().ToQueryResultByCondition(queryCondition);
        }

        public void SaveWorkInstruction(int sopId, List<WorkInstructionDto> entities)
        {
            if (sopId <= 0 || !_DbContext.Sop.Any(s => s.SopId == sopId))
                throw new BusinessException("关联的作业规程不存在，请检查。");

            SaveWorkInstructionInternal(sopId, entities);
        }

        private void SaveWorkInstructionInternal(int sopId, ICollection<WorkInstructionDto> entities)
        {
            entities ??= new List<WorkInstructionDto>();
            var oldList = _DbContext.WorkInstruction.Where(w => w.SopId == sopId).ToList();

            foreach (var old in oldList)
            {
                if (!entities.Any(e => e.WiId == old.WiId))
                    _DbContext.WorkInstruction.Remove(old);
            }
            _DbContext.SaveChanges();

            foreach (var entity in entities)
            {
                var model = entity.WiId > 0
                    ? _DbContext.WorkInstruction.FirstOrDefault(w => w.WiId == entity.WiId && w.SopId == sopId)
                    : null;

                if (model == null)
                {
                    _DbContext.WorkInstruction.Add(new WorkInstruction
                    {
                        SopId = sopId,
                        WiType = entity.WiType,
                        WiSn = entity.WiSn,
                        WiCode = entity.WiCode,
                        WiTitle = entity.WiTitle,
                        WiContent = entity.WiContent,
                        WiFilePath = entity.WiFilePath,
                        WiFileUrl = entity.WiFileUrl,
                        Memo = entity.Memo ?? ""
                    });
                }
                else
                {
                    model.WiType = entity.WiType;
                    model.WiSn = entity.WiSn;
                    model.WiCode = entity.WiCode;
                    model.WiTitle = entity.WiTitle;
                    model.WiContent = entity.WiContent;
                    model.WiFilePath = entity.WiFilePath;
                    model.WiFileUrl = entity.WiFileUrl;
                    model.Memo = entity.Memo ?? "";
                }
            }

            _DbContext.SaveChanges();
        }

        private IQueryable<WorkInstructionDto> QueryWorkInstruction()
        {
            return from w in _DbContext.WorkInstruction.AsNoTracking()
                   select new WorkInstructionDto
                   {
                       WiId = w.WiId,
                       SopId = w.SopId,
                       WiType = w.WiType,
                       WiSn = w.WiSn,
                       WiCode = w.WiCode,
                       WiTitle = w.WiTitle,
                       WiContent = w.WiContent,
                       WiFilePath = w.WiFilePath,
                       WiFileUrl = w.WiFileUrl,
                       Memo = w.Memo
                   };
        }

        #endregion

        private void SyncBomCmptSub(int bomComponentId, ICollection<BomCmptSubDto> subs)
        {
            subs ??= new List<BomCmptSubDto>();
            var oldList = _DbContext.BomCmptSub.Where(x => x.BomComponentId == bomComponentId).ToList();
            foreach (var old in oldList)
            {
                if (!subs.Any(s => s.BomCmptSubId == old.BomCmptSubId))
                    _DbContext.BomCmptSub.Remove(old);
            }
            _DbContext.SaveChanges();

            foreach (var item in subs)
            {
                if (!_DbContext.Inventory.Any(m => m.InventoryId == item.MaterialId))
                    throw new BusinessException("当前选择的替代料不存在，请检查。");

                var model = item.BomCmptSubId > 0
                    ? _DbContext.BomCmptSub.FirstOrDefault(x => x.BomCmptSubId == item.BomCmptSubId && x.BomComponentId == bomComponentId)
                    : null;

                if (model == null)
                {
                    _DbContext.BomCmptSub.Add(new BomCmptSub
                    {
                        BomComponentId = bomComponentId,
                        MaterialId = item.MaterialId,
                        NQuantity = item.NQuantity,
                        DQuantity = item.DQuantity,
                        ToleranceCtl = item.ToleranceCtl,
                        LowerLimit = item.LowerLimit,
                        UpperLimit = item.UpperLimit,
                        WastageRate = item.WastageRate,
                        Memo = item.Memo ?? ""
                    });
                }
                else
                {
                    model.MaterialId = item.MaterialId;
                    model.NQuantity = item.NQuantity;
                    model.DQuantity = item.DQuantity;
                    model.ToleranceCtl = item.ToleranceCtl;
                    model.LowerLimit = item.LowerLimit;
                    model.UpperLimit = item.UpperLimit;
                    model.WastageRate = item.WastageRate;
                    model.Memo = item.Memo ?? "";
                }
            }

            _DbContext.SaveChanges();
        }
    }
}

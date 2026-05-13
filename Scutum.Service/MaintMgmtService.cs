using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public partial class MaintMgmtService : IMaintMgmtService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private readonly IHttpContextAccessor _HttpContext;

        public MaintMgmtService(ScutumContext context, IOptions<AppSettingArgs> settings, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _Appsetting = settings;
            _HttpContext = httpContext;
        }

        #region EqClass

        public void CreateEqClass(EqClassDto entity)
        {
            try
            {
                if (_DbContext.EqClass.Any(a => a.EqClassCode == entity.EqClassCode))
                    throw new BusinessException("设备分类编码重复，请检查");

                var model = new EqClass()
                {
                    EqClassId = 0,
                    EqClassCode = entity.EqClassCode,
                    EqClassName = entity.EqClassName,
                    ParentId = entity.ParentId,
                    Memo = entity.Memo ?? "",
                };

                _DbContext.EqClass.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateEqClass(EqClassDto entity)
        {
            try
            {
                var model = _DbContext.EqClass.Find(entity.EqClassId);
                if (model == null)
                    throw new BusinessException("设备分类不存在，请检查");

                if (_DbContext.EqClass.Any(a => a.EqClassCode == entity.EqClassCode && a.EqClassId != entity.EqClassId))
                    throw new BusinessException("设备分类编码重复，请检查");

                model.EqClassCode = entity.EqClassCode;
                model.EqClassName = entity.EqClassName;
                model.ParentId = entity.ParentId;
                model.Memo = entity.Memo;

                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteEqClassByID(int id)
        {
            try
            {
                var entity = _DbContext.EqClass.Find(id);
                if (entity == null)
                    throw new BusinessException("设备分类不存在，请检查");

                if (_DbContext.Eq.Any(m => m.EqClassId == id))
                    throw new BusinessException("设备分类下存在设备信息，不允许删除");

                _DbContext.EqClass.Remove(entity);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EqClassDto GetEqClassByID(int id)
        {
            try
            {
                var query = from a in _DbContext.EqClass.AsNoTracking()
                            where a.EqClassId == id
                            select new EqClassDto
                            {
                                EqClassId = a.EqClassId,
                                EqClassCode = a.EqClassCode,
                                EqClassName = a.EqClassName,
                                ParentId = a.ParentId,
                                Memo = a.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("设备分类不存在，请检查");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<EqClassDto> GetEqClassList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.EqClass.AsNoTracking()
                            select new EqClassDto
                            {
                                EqClassId = a.EqClassId,
                                EqClassCode = a.EqClassCode,
                                EqClassName = a.EqClassName,
                                ParentId = a.ParentId,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region Eq

        public List<Core.EnumEntry<Core.EquipmentStatus, int>> GetEqStatusList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.EquipmentStatus, int>();
            }
            catch
            {
                throw;
            }
        }

        #endregion
    }
}

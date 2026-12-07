using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class FactoryModelService : IFactoryModelService
    {
        private readonly ScutumContext _DbContext;
        private readonly IHttpContextAccessor _httpContext;

        public FactoryModelService(ScutumContext context, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _httpContext = httpContext;
        }

        public List<Core.EnumEntry<Core.PhysicalModelType, int>> GetPhysicalModelTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.PhysicalModelType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.WorkCenterType, int>> GetWorkCenterTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.WorkCenterType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.StorageType, int>> GetStorageTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.StorageType, int>();
            }
            catch
            {
                throw;
            }
        }

        #region Enterprise

        public void SetEnterprise(EnterpriseDto entity)
        {
            try
            {
                var model = _DbContext.Enterprise.FirstOrDefault(a => a.EnterpriseId == entity.EnterpriseId);
                if (model == null)
                {
                    var enterprise = new Enterprise()
                    {
                        EnterpriseId = entity.EnterpriseId,
                        EnterpriseCode = entity.EnterpriseCode,
                        EnterpriseName = entity.EnterpriseName,
                        EnterpriseShortName = entity.EnterpriseShortName,
                        EnterpriseLogo = entity.EnterpriseLogo,
                        EnterpriseSlogan = entity.EnterpriseSlogan,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.Enterprise.Add(enterprise);
                }
                else
                {
                    model.EnterpriseCode = entity.EnterpriseCode;
                    model.EnterpriseName = entity.EnterpriseName;
                    model.EnterpriseShortName = entity.EnterpriseShortName;
                    model.EnterpriseLogo = entity.EnterpriseLogo;
                    model.EnterpriseSlogan = entity.EnterpriseSlogan;
                    model.Memo = entity.Memo;
                }

                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EnterpriseDto GetEnterprise()
        {
            try
            {
                var query = from a in _DbContext.Enterprise.AsNoTracking()
                            select new EnterpriseDto
                            {
                                EnterpriseId = a.EnterpriseId,
                                EnterpriseCode = a.EnterpriseCode,
                                EnterpriseName = a.EnterpriseName,
                                EnterpriseShortName = a.EnterpriseShortName,
                                EnterpriseLogo = a.EnterpriseLogo,
                                EnterpriseSlogan = a.EnterpriseSlogan,
                                Memo = a.Memo,
                            };

                return query.FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Site

        public int CreateSite(SiteDto entity)
        {
            try
            {
                if (_DbContext.Site.Any(m => m.SiteCode == entity.SiteCode))
                    throw new BusinessException("工厂编码重复，请检查");

                var model = new Site()
                {
                    SiteId = 0,
                    EnterpriseId = entity.EnterpriseId,
                    SiteCode = entity.SiteCode,
                    SiteName = entity.SiteName,
                    Memo = entity.Memo ?? "",
                    Latitude = entity.Latitude,
                    Longitude = entity.Longitude
                };

                _DbContext.Site.Add(model);
                _DbContext.SaveChanges();

                return model.SiteId;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateSite(SiteDto entity)
        {
            try
            {
                var model = _DbContext.Site.Find(entity.SiteId) ?? throw new BusinessException("工厂不存在，请检查");

                if (_DbContext.Site.Any(m => m.SiteCode == entity.SiteCode && m.SiteId != entity.SiteId))
                    throw new BusinessException("工厂编码重复，请检查");

                model.EnterpriseId = entity.EnterpriseId;
                model.SiteCode = entity.SiteCode;
                model.SiteName = entity.SiteName;
                model.Memo = entity.Memo;
                model.Latitude = entity.Latitude;
                model.Longitude = entity.Longitude;
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteSiteById(int id)
        {
            try
            {
                var model = _DbContext.Site.Find(id) ?? throw new BusinessException("工厂不存在，请检查");

                if (_DbContext.Area.Any(a => a.SiteId == model.SiteId))
                    throw new BusinessException("工厂下存在关联区域，不允许删除");

                _DbContext.Site.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public SiteDto GetSiteById(int id)
        {
            try
            {
                var query = from a in _DbContext.Site.AsNoTracking()
                            join b in _DbContext.Enterprise.AsNoTracking() on a.EnterpriseId equals b.EnterpriseId
                            where a.SiteId == id
                            select new SiteDto
                            {
                                SiteId = a.SiteId,
                                EnterpriseId = a.EnterpriseId,
                                EnterpriseCode = b.EnterpriseCode,
                                EnterpriseName = b.EnterpriseName,
                                EnterpriseShortName = b.EnterpriseShortName,
                                SiteCode = a.SiteCode,
                                SiteName = a.SiteName,
                                Longitude = a.Longitude,
                                Latitude = a.Latitude,
                                Memo = a.Memo,
                            };

                return query.FirstOrDefault() ?? throw new BusinessException("工厂不存在，请检查");
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<SiteDto> GetSiteList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Site.AsNoTracking()
                            join b in _DbContext.Enterprise.AsNoTracking() on a.EnterpriseId equals b.EnterpriseId
                            select new SiteDto
                            {
                                SiteId = a.SiteId,
                                EnterpriseId = a.EnterpriseId,
                                EnterpriseCode = b.EnterpriseCode,
                                EnterpriseName = b.EnterpriseName,
                                EnterpriseShortName = b.EnterpriseShortName,
                                SiteCode = a.SiteCode,
                                SiteName = a.SiteName,
                                Longitude = a.Longitude,
                                Latitude = a.Latitude,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Area

        public void CreateArea(AreaDto entity)
        {
            try
            {
                if (_DbContext.Area.Any(m => m.AreaCode == entity.AreaCode && entity.SiteCode == m.Site.SiteCode))
                    throw new BusinessException("区域编码重复，请检查");

                var model = new Area()
                {
                    AreaId = 0,
                    SiteId = entity.SiteId,
                    AreaCode = entity.AreaCode,
                    AreaName = entity.AreaName,
                    Memo = entity.Memo ?? "",
                    SortNo = entity.SortNo
                };

                _DbContext.Area.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateArea(AreaDto entity)
        {
            try
            {
                var model = _DbContext.Area.Find(entity.AreaId) ?? throw new BusinessException("区域不存在，请检查");

                if (_DbContext.Area.Any(m => m.AreaCode == entity.AreaCode && m.AreaId != entity.AreaId))
                    throw new BusinessException("区域编码重复，请检查");

                model.SiteId = entity.SiteId;
                model.AreaCode = entity.AreaCode;
                model.AreaName = entity.AreaName;
                model.Memo = entity.Memo;
                model.SortNo = entity.SortNo;
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteAreaById(int id)
        {
            try
            {
                var model = _DbContext.Area.Find(id) ?? throw new BusinessException("区域不存在，请检查");

                if (_DbContext.WorkCenter.Any(a => a.AreaId == model.AreaId))
                    throw new BusinessException("区域下存在关联生产中心，不允许删除");

                _DbContext.Area.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public AreaDto GetAreaById(int id)
        {
            try
            {
                var query = from a in _DbContext.Area.AsNoTracking()
                            join b in _DbContext.Site.AsNoTracking() on a.SiteId equals b.SiteId
                            where a.AreaId == id
                            select new AreaDto
                            {
                                AreaId = a.AreaId,
                                SiteId = a.SiteId,
                                SiteCode = b.SiteCode,
                                SiteName = b.SiteName,
                                AreaCode = a.AreaCode,
                                AreaName = a.AreaName,
                                Memo = a.Memo,
                                SortNo = a.SortNo
                            };

                return query.FirstOrDefault() ?? throw new BusinessException("区域不存在，请检查");
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<AreaDto> GetAreaList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Area.AsNoTracking()
                            join b in _DbContext.Site.AsNoTracking() on a.SiteId equals b.SiteId
                            orderby a.SortNo
                            select new AreaDto
                            {
                                AreaId = a.AreaId,
                                SiteId = a.SiteId,
                                SiteCode = b.SiteCode,
                                SiteName = b.SiteName,
                                AreaCode = a.AreaCode,
                                AreaName = a.AreaName,
                                Memo = a.Memo,
                                SortNo = a.SortNo,
                                HasWorkCenter = _DbContext.WorkCenter.Any(m => m.AreaId == a.AreaId),
                                HasStorageZone = _DbContext.StorageZone.Any(m => m.AreaId == a.AreaId)
                            };

                if (_httpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
                {
                    var value = _httpContext.HttpContext.Request.Headers["Area"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                        query = query.Where(m => areaIds.Contains(m.AreaId));
                    }
                }

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region WorkCenter

        public int CreateWorkCenter(WorkCenterDto entity)
        {
            try
            {
                if (_DbContext.WorkCenter.Any(m => m.WorkCenterCode == entity.WorkCenterCode))
                    throw new BusinessException("生产中心编码重复，请检查");

                var area = _DbContext.Area.Find(entity.AreaId);
                if (area == null)
                    throw new BusinessException("选择的区域不存在，请检查");

                var model = new WorkCenter()
                {
                    WorkCenterId = 0,
                    AreaId = entity.AreaId,
                    WorkCenterType = entity.WorkCenterType,
                    WorkCenterCode = entity.WorkCenterCode,
                    WorkCenterName = entity.WorkCenterName,
                    Memo = entity.Memo ?? "",
                };
                _DbContext.WorkCenter.Add(model);
                _DbContext.SaveChanges();

                return model.WorkCenterId;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateWorkCenter(WorkCenterDto entity)
        {
            try
            {
                var model = _DbContext.WorkCenter.Find(entity.WorkCenterId);
                if (model == null)
                    throw new BusinessException("生产中心不存在，请检查");

                if (_DbContext.WorkCenter.Any(m => m.WorkCenterCode == entity.WorkCenterCode && m.WorkCenterId != entity.WorkCenterId))
                    throw new BusinessException("生产中心编码重复，请检查");

                var area = _DbContext.Area.Find(entity.AreaId);
                if (area == null)
                    throw new BusinessException("选择的区域不存在，请检查");

                model.AreaId = entity.AreaId;
                model.WorkCenterType = entity.WorkCenterType;
                model.WorkCenterCode = entity.WorkCenterCode;
                model.WorkCenterName = entity.WorkCenterName;
                model.Memo = entity.Memo;
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteWorkCenterById(int id)
        {
            try
            {
                var model = _DbContext.WorkCenter.Find(id);
                if (model == null)
                    throw new BusinessException("生产中心不存在，请检查");

                if (_DbContext.WorkUnit.Any(a => a.WorkCenterId == id))
                    throw new BusinessException("生产中心下存在关联生产单元，不允许删除");

                _DbContext.WorkCenter.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public WorkCenterDto GetWorkCenterById(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkCenter.AsNoTracking()
                            join b in _DbContext.Area.AsNoTracking() on a.AreaId equals b.AreaId
                            where a.WorkCenterId == id
                            select new WorkCenterDto
                            {
                                WorkCenterId = a.WorkCenterId,
                                AreaId = a.AreaId,
                                AreaCode = b.AreaCode,
                                AreaName = b.AreaName,
                                WorkCenterType = a.WorkCenterType,
                                WorkCenterCode = a.WorkCenterCode,
                                WorkCenterName = a.WorkCenterName,
                                Memo = a.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("生产中心不存在，请检查");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<WorkCenterDto> GetWorkCenterList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkCenter.AsNoTracking()
                            join b in _DbContext.Area.AsNoTracking() on a.AreaId equals b.AreaId
                            select new WorkCenterDto
                            {
                                WorkCenterId = a.WorkCenterId,
                                AreaId = a.AreaId,
                                AreaCode = b.AreaCode,
                                AreaName = b.AreaName,
                                WorkCenterType = a.WorkCenterType,
                                WorkCenterCode = a.WorkCenterCode,
                                WorkCenterName = a.WorkCenterName,
                                WorkCenterSpec = "",
                                Memo = a.Memo
                            };

                query = query.ToQueryableByCondition(queryCondition);
                var result = query.ToQueryResultByCondition(queryCondition?.PageCondition);
                FillWorkCenterSpecs(result.Collection);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 为列表项填充 WorkCenterSpec：取各中心 WorkUnitCode 最大的 WorkUnit 下主机设备的 EqSpec。
        /// </summary>
        private void FillWorkCenterSpecs(List<WorkCenterDto> items)
        {
            if (items == null || items.Count == 0)
                return;

            var workCenterIds = items.Select(a => a.WorkCenterId).ToList();
            var workUnitList = _DbContext.WorkUnit.AsNoTracking()
                .Where(a => workCenterIds.Contains(a.WorkCenterId))
                .ToList();

            var workUnitByWorkCenterId = workUnitList
                .GroupBy(w => w.WorkCenterId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.WorkUnitCode).First());

            var workUnitIds = workUnitByWorkCenterId.Values.Select(w => w.WorkUnitId).ToList();
            if (workUnitIds.Count == 0)
                return;

            var hostEqByWorkUnitId = _DbContext.EqUnitAsgmt.AsNoTracking()
                .Include(a => a.Eq)
                .Where(a => workUnitIds.Contains(a.WorkUnitId) && a.IsHost)
                .ToList()
                .GroupBy(a => a.WorkUnitId)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var item in items)
            {
                if (!workUnitByWorkCenterId.TryGetValue(item.WorkCenterId, out var workUnit))
                    continue;
                if (!hostEqByWorkUnitId.TryGetValue(workUnit.WorkUnitId, out var eqUnit))
                    continue;
                if (eqUnit.Eq != null)
                    item.WorkCenterSpec = eqUnit.Eq.EqSpec;
            }
        }


        #endregion

        #region WorkUnit

        public int CreateWorkUnit(WorkUnitDto entity)
        {
            try
            {
                if (_DbContext.WorkUnit.Any(m => m.WorkUnitCode == entity.WorkUnitCode))
                    throw new BusinessException("生产单元编码重复，请检查");

                var WorkCenter = _DbContext.WorkCenter.Find(entity.WorkCenterId);
                if (WorkCenter == null)
                    throw new BusinessException("生产中心不存在，请检查");

                // 判断是否是单单元生产中心，如果是单单元，则只能创建一个生产单元
                if (WorkCenter.WorkCenterType == Core.WorkCenterType.Single.ToInt32())
                {
                    if (_DbContext.WorkUnit.Any(a => a.WorkCenterId == entity.WorkCenterId))
                        throw new BusinessException("单单元生产中心下只能创建一个生产单元，请勿重复创建");
                }

                var model = new WorkUnit()
                {
                    WorkUnitId = 0,
                    WorkCenterId = entity.WorkCenterId,
                    WorkUnitCode = entity.WorkUnitCode,
                    WorkUnitName = entity.WorkUnitName,
                    Memo = entity.Memo ?? "",
                };

                _DbContext.WorkUnit.Add(model);
                _DbContext.SaveChanges();

                return model.WorkUnitId;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateWorkUnit(WorkUnitDto entity)
        {
            try
            {
                var model = _DbContext.WorkUnit.Find(entity.WorkUnitId);
                if (model == null)
                    throw new BusinessException("生产单元不存在，请检查");

                if (_DbContext.WorkUnit.Any(m => m.WorkUnitCode == entity.WorkUnitCode && m.WorkUnitId != entity.WorkUnitId))
                    throw new BusinessException("生产单元编码重复，请检查");

                var WorkCenter = _DbContext.WorkCenter.Find(entity.WorkCenterId);
                if (WorkCenter == null)
                    throw new BusinessException("生产中心不存在，请检查");

                // 判断是否是单单元生产中心，如果是单单元，则只能创建一个生产单元
                if (WorkCenter.WorkCenterType == Core.WorkCenterType.Single.ToInt32() && model.WorkCenterId != entity.WorkCenterId)
                {
                    if (_DbContext.WorkUnit.Any(a => a.WorkCenterId == entity.WorkCenterId))
                        throw new BusinessException("单单元生产中心下只能创建一个生产单元，请勿重复创建");
                }

                model.WorkCenterId = entity.WorkCenterId;
                model.WorkUnitCode = entity.WorkUnitCode;
                model.WorkUnitName = entity.WorkUnitName;
                model.Memo = entity.Memo;

                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteWorkUnitById(int id)
        {
            try
            {
                var model = _DbContext.WorkUnit.Find(id);
                if (model == null)
                    throw new BusinessException("生产单元不存在，请检查");

                if (_DbContext.EqUnitAsgmt.Any(a => a.WorkUnitId == id))
                    throw new BusinessException("生产单元下存在关联设备，不允许删除");

                _DbContext.WorkUnit.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public WorkUnitDto GetWorkUnitById(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkUnit.AsNoTracking()
                            join b in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals b.WorkCenterId
                            where a.WorkUnitId == id
                            select new WorkUnitDto
                            {
                                WorkUnitId = a.WorkUnitId,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterName = b.WorkCenterName,
                                WorkUnitCode = a.WorkUnitCode,
                                WorkUnitName = a.WorkUnitName,
                                Memo = a.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("生产单元不存在，请检查");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<WorkUnitDto> GetWorkUnitList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkUnit.AsNoTracking()
                            join b in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals b.WorkCenterId
                            select new WorkUnitDto
                            {
                                WorkUnitId = a.WorkUnitId,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterName = b.WorkCenterName,
                                WorkUnitCode = a.WorkUnitCode,
                                WorkUnitName = a.WorkUnitName,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CreateWorkUnitEq(EqDto entity, int workUnitId, bool isHost)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断设备分类是否存在
                    var eqClass = _DbContext.EqClass.Find(entity.EqClassId);
                    if (eqClass == null)
                        throw new BusinessException("选择的设备分类不存在，请检查");

                    // 判断 WorkUnit 是否存在
                    var workUnit = _DbContext.WorkUnit.Find(workUnitId);
                    if (workUnit == null)
                        throw new BusinessException("选择的生产单元不存在，请检查");

                    // 判断该生产单元下是否已存在主机
                    if (isHost)
                    {
                        if (_DbContext.EqUnitAsgmt.Any(a => a.WorkUnitId == workUnitId && a.IsHost == true))
                            throw new BusinessException("选择的生产单元已存在主机，请检查");
                    }

                    // 检查设备编码是否重复
                    if (_DbContext.Eq.Any(w => w.EqCode == entity.EqCode))
                        throw new BusinessException("设备编码重复，请检查");

                    // 先创建 DigitalEntity
                    var digitalEntity = new DigitalEntity()
                    {
                        DigitalEntityId = 0,
                        DigitalEntityTypeId = entity.DigitalEntityTypeId,
                        IsEnable = entity.IsEnable,
                    };
                    _DbContext.DigitalEntity.Add(digitalEntity);
                    _DbContext.SaveChanges();

                    // 创建 Eq
                    var model = new Eq()
                    {
                        EqId = 0,
                        EqClassId = entity.EqClassId,
                        DigitalEntityId = digitalEntity.DigitalEntityId,
                        EqCode = entity.EqCode,
                        EqName = entity.EqName,
                        EqBrand = entity.EqBrand,
                        EqSpec = entity.EqSpec,
                        IsEnable = entity.IsEnable,
                        Memo = entity.Memo ?? "",
                        DeptId = NormalizeEqDeptId(entity.DeptId),
                    };
                    _DbContext.Eq.Add(model);
                    _DbContext.SaveChanges();

                    // 创建 EqUnitAsgmt
                    var eqUnitAsgmt = new EqUnitAsgmt()
                    {
                        Id = 0,
                        EqId = model.EqId,
                        WorkUnitId = workUnitId,
                        IsHost = isHost
                    };
                    _DbContext.EqUnitAsgmt.Add(eqUnitAsgmt);
                    _DbContext.SaveChanges();

                    if (entity.EqImage != null && entity.EqImage.Count > 0)
                    {
                        foreach (var item in entity.EqImage)
                        {
                            if (!string.IsNullOrEmpty(item.ServerPath))
                            {
                                _DbContext.Attachment.Add(new Attachment()
                                {
                                    AttachmentId = 0,
                                    SourceType = "Eq",
                                    SourceId = model.EqId,
                                    ServerPath = item.ServerPath,
                                    FileType = Path.GetExtension(item.ServerPath),
                                    FileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                    FileMD5 = "",
                                    ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                    UploadDateTime = DateTime.Now,
                                    Memo = item.Memo ?? "",
                                });

                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateWorkUnitEq(EqDto entity, int workUnitId, bool isHost)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断设备是否存在
                    var model = _DbContext.Eq.FirstOrDefault(a => a.EqId == entity.EqId);
                    if (model == null)
                        throw new BusinessException("设备不存在，请检查");

                    // 判断设备分类是否存在
                    var eqClass = _DbContext.EqClass.Find(entity.EqClassId);
                    if (eqClass == null)
                        throw new BusinessException("选择的设备分类不存在，请检查");

                    // 判断 WorkUnit 是否存在
                    var workUnit = _DbContext.WorkUnit.Find(workUnitId);
                    if (workUnit == null)
                        throw new BusinessException("选择的生产单元不存在，请检查");

                    // 判断该生产单元下是否已存在主机
                    if (isHost)
                    {
                        if (_DbContext.EqUnitAsgmt.Any(a => a.WorkUnitId == workUnitId && a.IsHost == true && a.EqId != model.EqId))
                            throw new BusinessException("选择的生产单元已存在主机，请检查");
                    }

                    // 代码重复检查
                    if (_DbContext.Eq.Any(w => w.EqCode == entity.EqCode && w.EqId != entity.EqId))
                        throw new BusinessException("设备编码重复，请检查");

                    // 修改 Eq
                    model.EqClassId = entity.EqClassId;
                    model.EqCode = entity.EqCode;
                    model.EqName = entity.EqName;
                    model.EqBrand = entity.EqBrand;
                    model.EqSpec = entity.EqSpec;
                    model.Memo = entity.Memo;
                    model.DeptId = NormalizeEqDeptId(entity.DeptId);
                    _DbContext.SaveChanges();

                    // 修改 EqUnitAsgmt
                    var eqUnitAsgmt = _DbContext.EqUnitAsgmt.FirstOrDefault(a => a.EqId == model.EqId);
                    if (eqUnitAsgmt != null)
                    {
                        eqUnitAsgmt.WorkUnitId = workUnitId;
                        eqUnitAsgmt.IsHost = isHost;
                        _DbContext.SaveChanges();
                    }

                    // 查询附件
                    var attachments = _DbContext.Attachment.Where(p => p.SourceType == "Eq" && p.SourceId == entity.EqId).ToList();

                    foreach (var itemOld in attachments)
                    {
                        if (!entity.EqImage.Any(m => m.FileName == itemOld.FileName))
                        {
                            _DbContext.Attachment.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.EqImage != null && entity.EqImage.Count > 0)
                    {
                        foreach (var item in entity.EqImage)
                        {
                            var image = attachments.FirstOrDefault(m => m.FileName == item.FileName);
                            if (image == null)
                            {
                                if (!string.IsNullOrEmpty(item.ServerPath))
                                {
                                    _DbContext.Attachment.Add(new Attachment()
                                    {
                                        AttachmentId = 0,
                                        SourceType = "Eq",
                                        SourceId = model.EqId,
                                        ServerPath = item.ServerPath,
                                        FileType = Path.GetExtension(item.ServerPath),
                                        FileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                        FileMD5 = "",
                                        ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                        UploadDateTime = DateTime.Now,
                                        Memo = item.Memo ?? "",
                                    });

                                    _DbContext.SaveChanges();
                                }
                            }
                            else
                            {
                                image.ServerPath = item.ServerPath;
                                image.FileType = Path.GetExtension(item.ServerPath);
                                image.FileName = Path.GetFileNameWithoutExtension(item.ServerPath);
                                image.ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath);
                                image.UploadDateTime = DateTime.Now;
                                image.Memo = item.Memo;

                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<EqDto> GetWorkUnitEqList(int workUnitId)
        {
            try
            {
                var query = from a in _DbContext.EqUnitAsgmt.AsNoTracking()
                            join b in _DbContext.Eq.AsNoTracking() on a.EqId equals b.EqId
                            join c in _DbContext.EqClass.AsNoTracking() on b.EqClassId equals c.EqClassId
                            join d in _DbContext.DigitalEntity.AsNoTracking() on b.DigitalEntityId equals d.DigitalEntityId
                            join e in _DbContext.DigitalEntityType.AsNoTracking() on d.DigitalEntityTypeId equals e.DigitalEntityTypeId
                            join dept in _DbContext.Department.AsNoTracking() on b.DeptId equals (int?)dept.DeptId into deptTemp
                            from ds in deptTemp.DefaultIfEmpty()
                            where a.WorkUnitId == workUnitId
                            select new EqDto
                            {
                                EqId = a.EqId,
                                EqClassId = b.EqClassId,
                                EqClassCode = c.EqClassCode,
                                EqClassName = c.EqClassName,
                                DigitalEntityId = b.DigitalEntityId,
                                DigitalEntityTypeId = d.DigitalEntityTypeId,
                                DigitalEntityTypeCode = e.DigitalEntityTypeCode,
                                DigitalEntityTypeName = e.DigitalEntityTypeName,
                                DigitalEntityTypeIcon = e.DigitalEntityTypeIcon,
                                IsHost = a.IsHost,
                                EqCode = b.EqCode,
                                EqName = b.EqName,
                                EqSpec = b.EqSpec,
                                EqBrand = b.EqBrand,
                                IsEnable = b.IsEnable,
                                Memo = b.Memo,
                                DeptId = b.DeptId,
                                DeptCode = ds == null ? "" : ds.DeptCode,
                                DeptName = ds == null ? "" : ds.DeptName,
                                EqImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                           where aa.SourceType == "Eq" && aa.SourceId == a.EqId
                                           select new AttachmentDto
                                           {
                                               AttachmentId = aa.AttachmentId,
                                               ServerPath = aa.ServerPath,
                                               SourceType = aa.SourceType,
                                               SourceId = aa.SourceId,
                                               FileName = aa.FileName,
                                               FileType = aa.FileType,
                                               ServerFileName = aa.ServerFileName,
                                               UploadDateTime = aa.UploadDateTime,
                                               Memo = aa.Memo
                                           }).ToList()
                            };


                return query.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void SaveUnitEqAsgmt(int workUnitId, List<EqDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断 WorkUnit 是否存在
                    var workUnit = _DbContext.WorkUnit.Find(workUnitId);
                    if (workUnit == null)
                        throw new BusinessException("选择的生产单元不存在，请检查");

                    // 判断该生产单元下是否已存在主机
                    if (entities.Count(a => a.IsHost == true) > 1)
                        throw new BusinessException("选择的生产单元下只能指定一台主机，请检查");

                    // 找到这个 WorkUnit 下的对应的设备
                    var oldEqUnitAsgmts = _DbContext.EqUnitAsgmt.Include(a => a.Eq).Where(a => a.WorkUnitId == workUnitId).ToList();

                    //已旧明细为目标取得删除明细
                    foreach (var oldEqUnitAsgmt in oldEqUnitAsgmts)
                    {
                        if (!entities.Any(m => m.EqId == oldEqUnitAsgmt.EqId))
                        {
                            _DbContext.EqUnitAsgmt.Remove(oldEqUnitAsgmt);
                        }

                        _DbContext.SaveChanges();
                    }

                    foreach (var entity in entities)
                    {
                        var eqUnitAsgmt = _DbContext.EqUnitAsgmt.FirstOrDefault(a => a.EqId == entity.EqId && a.WorkUnitId == workUnitId);
                        if (eqUnitAsgmt == null)
                        {
                            // 创建 EqUnitAsgmt
                            _DbContext.EqUnitAsgmt.Add(new EqUnitAsgmt()
                            {
                                Id = 0,
                                EqId = entity.EqId,
                                WorkUnitId = workUnitId,
                                IsHost = entity.IsHost,
                            });
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            eqUnitAsgmt.WorkUnitId = workUnitId;
                            eqUnitAsgmt.IsHost = entity.IsHost;
                            _DbContext.SaveChanges();
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Eq

        public List<Core.EnumEntry<Core.EqFuncType, int>> GetEqFuncTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.EqFuncType, int>();
            }
            catch
            {
                throw;
            }
        }

        public void CreateEq(EqDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断设备分类是否存在
                    var eqClass = _DbContext.EqClass.Find(entity.EqClassId);
                    if (eqClass == null)
                        throw new BusinessException("选择的设备分类不存在，请检查");

                    // 检查设备编码是否重复
                    if (_DbContext.Eq.Any(w => w.EqCode == entity.EqCode))
                        throw new BusinessException("设备编码重复，请检查");

                    // 先创建DigitalEntity
                    var digitalEntity = new DigitalEntity()
                    {
                        DigitalEntityId = 0,
                        DigitalEntityTypeId = entity.DigitalEntityTypeId,
                        IsEnable = entity.IsEnable,
                    };
                    _DbContext.DigitalEntity.Add(digitalEntity);
                    _DbContext.SaveChanges();

                    // 创建Eq
                    var model = new Eq()
                    {
                        EqId = 0,
                        EqClassId = entity.EqClassId,
                        DigitalEntityId = digitalEntity.DigitalEntityId,
                        EqCode = entity.EqCode,
                        EqName = entity.EqName,
                        EqBrand = entity.EqBrand,
                        EqSpec = entity.EqSpec,
                        IsEnable = entity.IsEnable,
                        Memo = entity.Memo ?? "",
                        DeptId = NormalizeEqDeptId(entity.DeptId),
                    };
                    _DbContext.Eq.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.EqImage != null && entity.EqImage.Count > 0)
                    {
                        foreach (var item in entity.EqImage)
                        {
                            if (!string.IsNullOrEmpty(item.ServerPath))
                            {
                                _DbContext.Attachment.Add(new Attachment()
                                {
                                    AttachmentId = 0,
                                    SourceType = "Eq",
                                    SourceId = model.EqId,
                                    ServerPath = item.ServerPath,
                                    FileType = Path.GetExtension(item.ServerPath),
                                    FileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                    FileMD5 = "",
                                    ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                    UploadDateTime = DateTime.Now,
                                    Memo = item.Memo ?? "",
                                });

                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateEq(EqDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断设备是否存在
                    var model = _DbContext.Eq.FirstOrDefault(a => a.EqId == entity.EqId);
                    if (model == null)
                        throw new BusinessException("设备不存在，请检查");

                    // 判断设备分类是否存在
                    var eqClass = _DbContext.EqClass.Find(entity.EqClassId);
                    if (eqClass == null)
                        throw new BusinessException("选择的设备分类不存在，请检查");

                    // 代码重复检查
                    if (_DbContext.Eq.Any(w => w.EqCode == entity.EqCode && w.EqId != entity.EqId))
                        throw new BusinessException("设备编码重复，请检查");

                    // 修改Eq
                    model.EqClassId = entity.EqClassId;
                    model.EqCode = entity.EqCode;
                    model.EqName = entity.EqName;
                    model.EqBrand = entity.EqBrand;
                    model.EqSpec = entity.EqSpec;
                    model.Memo = entity.Memo;
                    model.DeptId = NormalizeEqDeptId(entity.DeptId);
                    _DbContext.SaveChanges();

                    // 查询附件
                    var attachments = _DbContext.Attachment.Where(p => p.SourceType == "Eq" && p.SourceId == entity.EqId).ToList();

                    foreach (var itemOld in attachments)
                    {
                        if (!entity.EqImage.Any(m => m.FileName == itemOld.FileName))
                        {
                            _DbContext.Attachment.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.EqImage != null && entity.EqImage.Count > 0)
                    {
                        foreach (var item in entity.EqImage)
                        {
                            var image = attachments.FirstOrDefault(m => m.FileName == item.FileName);
                            if (image == null)
                            {
                                if (!string.IsNullOrEmpty(item.ServerPath))
                                {
                                    _DbContext.Attachment.Add(new Attachment()
                                    {
                                        AttachmentId = 0,
                                        SourceType = "Eq",
                                        SourceId = model.EqId,
                                        ServerPath = item.ServerPath,
                                        FileType = Path.GetExtension(item.ServerPath),
                                        FileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                        FileMD5 = "",
                                        ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                        UploadDateTime = DateTime.Now,
                                        Memo = item.Memo ?? "",
                                    });

                                    _DbContext.SaveChanges();
                                }
                            }
                            else
                            {
                                image.ServerPath = item.ServerPath;
                                image.FileType = Path.GetExtension(item.ServerPath);
                                image.FileName = Path.GetFileNameWithoutExtension(item.ServerPath);
                                image.ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath);
                                image.UploadDateTime = DateTime.Now;
                                image.Memo = item.Memo;

                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 删除 Eq
        /// </summary>
        /// <param name="eqId"></param>
        public void DeleteEq(int eqId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断 Eq 是否存在
                    var eq = _DbContext.Eq.Find(eqId);
                    if (eq == null)
                        throw new BusinessException("设备不存在，请检查");

                    // 获取 Eq 对应的 DigitalEntity
                    var digitalEntityId = eq.DigitalEntityId;

                    // 删除 Eq 对应的附件（目前为图片）
                    _DbContext.Attachment.RemoveRange(_DbContext.Attachment.Where(a => a.SourceType == "Eq" && a.SourceId == eqId));
                    _DbContext.SaveChanges();

                    // 删除 Eq 对应的状态聚合
                    _DbContext.EqStatusConcat.RemoveRange(_DbContext.EqStatusConcat.Where(a => a.EqId == eqId));
                    _DbContext.SaveChanges();

                    _DbContext.EqUnitAsgmt.RemoveRange(_DbContext.EqUnitAsgmt.Where(a => a.EqId == eqId));
                    _DbContext.SaveChanges();

                    // 删除 Eq
                    _DbContext.Eq.Remove(eq);
                    _DbContext.SaveChanges();

                    // 删除 Eq 对应的 DigitalEntity 的参数
                    _DbContext.DigitalEntityParamItem.RemoveRange(_DbContext.DigitalEntityParamItem.Where(a => a.DigitalEntityId == digitalEntityId));
                    _DbContext.SaveChanges();

                    // 删除 Eq 对应的 DigitalEntity 的属性
                    _DbContext.DigitalEntityPropItem.RemoveRange(_DbContext.DigitalEntityPropItem.Where(a => a.DigitalEntityId == digitalEntityId));
                    _DbContext.SaveChanges();

                    // 删除 Eq 对应的 DigitalEntity
                    _DbContext.DigitalEntity.RemoveRange(_DbContext.DigitalEntity.Where(a => a.DigitalEntityId == digitalEntityId));
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void EnableEq(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Eq.Find(id);
                    if (model == null)
                        throw new BusinessException("设备不存在，请检查");

                    var digitalEntity = _DbContext.DigitalEntity.Find(model.DigitalEntityId);
                    if (digitalEntity == null)
                        throw new BusinessException("设备不存在，请检查");

                    model.IsEnable = true;
                    _DbContext.SaveChanges();

                    digitalEntity.IsEnable = true;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DisableEq(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Eq.Find(id);
                    if (model == null)
                        throw new BusinessException("设备不存在，请检查");

                    var digitalEntity = _DbContext.DigitalEntity.Find(model.DigitalEntityId);
                    if (digitalEntity == null)
                        throw new BusinessException("设备不存在，请检查");

                    model.IsEnable = false;
                    _DbContext.SaveChanges();

                    digitalEntity.IsEnable = false;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EqDto GetEqById(int id)
        {
            try
            {
                var query = from a in _DbContext.Eq.AsNoTracking()
                            join b in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals b.EqClassId
                            join c in _DbContext.DigitalEntity.AsNoTracking() on a.DigitalEntityId equals c.DigitalEntityId
                            join d in _DbContext.DigitalEntityType.AsNoTracking() on c.DigitalEntityTypeId equals d.DigitalEntityTypeId
                            join e in _DbContext.EqUnitAsgmt.AsNoTracking() on a.EqId equals e.EqId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            join f in _DbContext.WorkUnit.AsNoTracking() on es.WorkUnitId equals f.WorkUnitId into fTemp
                            from fs in fTemp.DefaultIfEmpty()
                            join g in _DbContext.WorkCenter.AsNoTracking() on fs.WorkCenterId equals g.WorkCenterId into gTemp
                            from gs in gTemp.DefaultIfEmpty()
                            join h in _DbContext.Area.AsNoTracking() on gs.AreaId equals h.AreaId into hTemp
                            from hs in hTemp.DefaultIfEmpty()
                            join st in _DbContext.Site.AsNoTracking() on hs.SiteId equals st.SiteId into stTemp
                            from sts in stTemp.DefaultIfEmpty()
                            join dept in _DbContext.Department.AsNoTracking() on a.DeptId equals (int?)dept.DeptId into deptTemp
                            from ds in deptTemp.DefaultIfEmpty()
                            where a.EqId == id
                            select new EqDto
                            {
                                EqId = a.EqId,
                                EqClassId = a.EqClassId,
                                EqClassCode = b.EqClassCode,
                                EqClassName = b.EqClassName,
                                DigitalEntityId = a.DigitalEntityId,
                                DigitalEntityTypeId = c.DigitalEntityTypeId,
                                DigitalEntityTypeCode = d.DigitalEntityTypeCode,
                                DigitalEntityTypeName = d.DigitalEntityTypeName,
                                DigitalEntityTypeIcon = d.DigitalEntityTypeIcon,
                                EqCode = a.EqCode,
                                EqName = a.EqName,
                                EqSpec = a.EqSpec,
                                EqBrand = a.EqBrand,
                                IsEnable = a.IsEnable,
                                Memo = a.Memo,
                                DeptId = a.DeptId,
                                DeptCode = ds == null ? "" : ds.DeptCode,
                                DeptName = ds == null ? "" : ds.DeptName,
                                SiteId = sts == null ? 0 : sts.SiteId,
                                SiteCode = sts == null ? "" : sts.SiteCode,
                                SiteName = sts == null ? "" : sts.SiteName,
                                AreaId = hs == null ? 0 : hs.AreaId,
                                WorkCenterId = gs == null ? 0 : gs.WorkCenterId,
                                WorkUnitId = es == null ? 0 : es.WorkUnitId,
                                WorkUnitCode = es == null ? "" : fs.WorkUnitCode,
                                WorkUnitName = es == null ? "" : fs.WorkUnitName,
                                IsHost = es == null ? false : es.IsHost,
                                EqImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                           where aa.SourceType == "Eq" && aa.SourceId == a.EqId
                                           select new AttachmentDto
                                           {
                                               AttachmentId = aa.AttachmentId,
                                               ServerPath = aa.ServerPath,
                                               SourceType = aa.SourceType,
                                               SourceId = aa.SourceId,
                                               FileName = aa.FileName,
                                               FileType = aa.FileType,
                                               ServerFileName = aa.ServerFileName,
                                               UploadDateTime = aa.UploadDateTime,
                                               Memo = aa.Memo
                                           }).ToList()
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("设备不存在，请检查");
                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<EqDto> GetEqList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Eq.AsNoTracking()
                            join b in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals b.EqClassId
                            join c in _DbContext.DigitalEntity.AsNoTracking() on a.DigitalEntityId equals c.DigitalEntityId
                            join d in _DbContext.DigitalEntityType.AsNoTracking() on c.DigitalEntityTypeId equals d.DigitalEntityTypeId
                            join e in _DbContext.EqUnitAsgmt.AsNoTracking() on a.EqId equals e.EqId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            join f in _DbContext.WorkUnit.AsNoTracking() on es.WorkUnitId equals f.WorkUnitId into fTemp
                            from fs in fTemp.DefaultIfEmpty()
                            join g in _DbContext.WorkCenter.AsNoTracking() on fs.WorkCenterId equals g.WorkCenterId into gTemp
                            from gs in gTemp.DefaultIfEmpty()
                            join h in _DbContext.Area.AsNoTracking() on gs.AreaId equals h.AreaId into hTemp
                            from hs in hTemp.DefaultIfEmpty()
                            join st in _DbContext.Site.AsNoTracking() on hs.SiteId equals st.SiteId into stTemp
                            from sts in stTemp.DefaultIfEmpty()
                            join dept in _DbContext.Department.AsNoTracking() on a.DeptId equals (int?)dept.DeptId into deptTemp
                            from ds in deptTemp.DefaultIfEmpty()
                            select new EqDto
                            {
                                EqId = a.EqId,
                                EqClassId = a.EqClassId,
                                EqClassCode = b.EqClassCode,
                                EqClassName = b.EqClassName,
                                DigitalEntityId = a.DigitalEntityId,
                                DigitalEntityTypeId = c.DigitalEntityTypeId,
                                DigitalEntityTypeCode = d.DigitalEntityTypeCode,
                                DigitalEntityTypeName = d.DigitalEntityTypeName,
                                DigitalEntityTypeIcon = d.DigitalEntityTypeIcon,
                                EqCode = a.EqCode,
                                EqName = a.EqName,
                                EqSpec = a.EqSpec,
                                EqBrand = a.EqBrand,
                                IsEnable = a.IsEnable,
                                Memo = a.Memo,
                                DeptId = a.DeptId,
                                DeptCode = ds == null ? "" : ds.DeptCode,
                                DeptName = ds == null ? "" : ds.DeptName,
                                SiteId = sts == null ? 0 : sts.SiteId,
                                SiteCode = sts == null ? "" : sts.SiteCode,
                                SiteName = sts == null ? "" : sts.SiteName,
                                AreaId = hs == null ? 0 : hs.AreaId,
                                WorkCenterId = gs == null ? 0 : gs.WorkCenterId,
                                WorkUnitId = es == null ? 0 : es.WorkUnitId,
                                WorkUnitCode = fs == null ? "" : fs.WorkUnitCode,
                                WorkUnitName = fs == null ? "" : fs.WorkUnitName,
                                IsHost = es == null ? false : es.IsHost,
                                EqImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                           where aa.SourceType == "Eq" && aa.SourceId == a.EqId
                                           select new AttachmentDto
                                           {
                                               AttachmentId = aa.AttachmentId,
                                               ServerPath = aa.ServerPath,
                                               SourceType = aa.SourceType,
                                               SourceId = aa.SourceId,
                                               FileName = aa.FileName,
                                               FileType = aa.FileType,
                                               ServerFileName = aa.ServerFileName,
                                               UploadDateTime = aa.UploadDateTime,
                                               Memo = aa.Memo
                                           }).ToList()
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 设备部门可空。未填或小于等于 0 时存空；填写时校验部门存在。
        /// </summary>
        private int? NormalizeEqDeptId(int? deptId)
        {
            if (deptId is null || deptId <= 0)
                return null;
            if (!_DbContext.Department.Any(x => x.DeptId == deptId))
                throw new BusinessException("所选部门不存在，请检查");
            return deptId;
        }

        #region EqParam

        public List<EqParamItemDto> GetEqParamRealTimeData(int eqId, int eqParamTypeId)
        {
            try
            {
                // 根据设备ID以及参数类型ID获取设备参数列表
                var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                  join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                  join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                  join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                  join e in _DbContext.DigitalEntityParamClass.AsNoTracking() on b.DigitalEntityParamClassId equals e.DigitalEntityParamClassId
                                  where d.EqId == eqId && b.DigitalEntityParamTypeId == eqParamTypeId
                                  select new
                                  {
                                      d.EqId,
                                      a.DigitalEntityId,
                                      e.DigitalEntityParamClassCode,
                                      a.ParamId,
                                      c.ParamCode,
                                      c.ParamName,
                                      a.TagId
                                  }).ToList();

                // 存在性检查
                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                var paramItemsByParamId = paramItems.GroupBy(a => a.ParamId).Select(a => a.First()).ToList();
                var tagIds = paramItemsByParamId.Select(a => a.TagId).Distinct().ToList();

                var newestList = IIoT.DataPool.Instance.NewestTagList;
                Dictionary<int, TagDto>? newestByTagId = null;
                if (newestList != null)
                {
                    newestByTagId = newestList
                        .Where(a => tagIds.Contains(a.TagId))
                        .GroupBy(a => a.TagId)
                        .ToDictionary(g => g.Key, g => g.First());
                }

                List<EqParamItemDto> eqParamItems = new List<EqParamItemDto>();
                foreach (var paramItem in paramItemsByParamId)
                {
                    if (newestByTagId == null || !newestByTagId.TryGetValue(paramItem.TagId, out var paramTag))
                        continue;

                    eqParamItems.Add(new EqParamItemDto()
                    {
                        EqId = eqId,
                        ParamId = paramItem.ParamId,
                        ParamCode = paramItem.ParamCode,
                        ParamName = paramItem.ParamName,
                        ClassCode = paramItem.DigitalEntityParamClassCode,
                        TagId = paramItem.TagId,
                        TagName = "",
                        TagFullName = "",
                        TagValue = paramTag.RealtimeValue,
                        LastUpdateTime = paramTag.LastUpdateTime.ToLocalTime(),
                    });
                }

                return eqParamItems;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<EqParamItemDto> GetEqParamHistoricalData(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                  join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                  join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                  join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                  where d.EqId == eqId && b.DigitalEntityParamTypeId == eqParamTypeId
                                  select new
                                  {
                                      d.EqId,
                                      a.DigitalEntityId,
                                      a.ParamId,
                                      c.ParamCode,
                                      c.ParamName,
                                      a.TagId
                                  }).ToList();

                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                // 与原逻辑保持一致：同一 ParamId 仅取首个参数配置对应的 TagId。
                var paramItemsByParamId = paramItems
                    .GroupBy(a => a.ParamId)
                    .Select(a => a.First())
                    .ToList();
                var tagIds = paramItemsByParamId.Select(a => a.TagId).Distinct().ToList();

                var results = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => a.timestamp >= beginDateTime && a.timestamp <= endDateTime && tagIds.Contains(a.tagid))
                    .OrderBy(a => a.timestamp)
                    .ToList();

                var resultsByTagId = results
                    .GroupBy(a => a.tagid)
                    .ToDictionary(a => a.Key, a => a.ToList());

                List<EqParamItemDto> eqParamItems = new List<EqParamItemDto>();
                foreach (var paramItem in paramItemsByParamId)
                {
                    if (!resultsByTagId.TryGetValue(paramItem.TagId, out var paramTags) || paramTags.Count <= 0)
                        continue;

                    foreach (var paramTag in paramTags)
                    {
                        eqParamItems.Add(new EqParamItemDto()
                        {
                            EqId = eqId,
                            ParamId = paramItem.ParamId,
                            ParamCode = paramItem.ParamCode,
                            ParamName = paramItem.ParamName,
                            TagId = paramItem.TagId,
                            TagName = "",
                            TagFullName = "",
                            TagValue = paramTag.tagvalue,
                            LastUpdateTime = paramTag.timestamp.ToLocalTime(),
                        });
                    }
                }

                return eqParamItems;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<EqParamItemDto> GetEqParamChangedData(int eqId, int paramId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var paramItem = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                 join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                 join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                 join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                 where d.EqId == eqId && a.ParamId == paramId
                                 select new
                                 {
                                     d.EqId,
                                     d.EqCode,
                                     d.EqName,
                                     a.DigitalEntityId,
                                     a.ParamId,
                                     c.ParamCode,
                                     c.ParamName,
                                     a.TagId
                                 }).FirstOrDefault();

                if (paramItem == null)
                    return null;

                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                var results = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => a.tagid == paramItem.TagId && a.timestamp > beginDateTime && a.timestamp < endDateTime)
                    .OrderBy(a => a.timestamp)
                    .ToList();

                List<EqParamItemDto> eqParamItems = new List<EqParamItemDto>();
                var seenValues = new HashSet<string>();
                foreach (var result in results)
                {
                    if (!seenValues.Add(result.tagvalue))
                        continue;

                    eqParamItems.Add(new EqParamItemDto()
                    {
                        EqId = eqId,
                        EqCode = paramItem.EqCode,
                        EqName = paramItem.EqName,
                        ParamId = paramItem.ParamId,
                        ParamCode = paramItem.ParamCode,
                        ParamName = paramItem.ParamName,
                        TagId = paramItem.TagId,
                        TagName = "",
                        TagFullName = "",
                        TagValue = result.tagvalue,
                        LastUpdateTime = result.timestamp.ToLocalTime(),
                    });
                }

                return eqParamItems;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<TagValueDto> GetEqParamTimeSeriesData(int eqId, int paramId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var paramItem = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                 join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                 join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                 join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                 where d.EqId == eqId && a.ParamId == paramId
                                 select new
                                 {
                                     d.EqId,
                                     a.DigitalEntityId,
                                     a.ParamId,
                                     c.ParamCode,
                                     c.ParamName,
                                     a.TagId
                                 }).FirstOrDefault();

                if (paramItem == null)
                    return null;

                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                return _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => a.tagid == paramItem.TagId && a.timestamp >= beginDateTime && a.timestamp <= endDateTime)
                    .OrderBy(a => a.timestamp)
                    .Select(a => new TagValueDto
                    {
                        TagId = a.tagid,
                        TagValue = a.tagvalue,
                        Timestamp = a.timestamp.ToLocalTime(),
                    })
                    .ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<TagValueToCountDto> GetEqParamToCountData(int eqId, int eqParamTypeId, string targetParamValue, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var eqQuery = eqId == 0
                    ? _DbContext.Eq.AsNoTracking().Where(a => a.IsEnable == true)
                    : _DbContext.Eq.AsNoTracking().Where(a => a.EqId == eqId && a.IsEnable == true);

                var eqs = eqQuery.ToList();

                var eqIDs = eqs.Select(a => a.EqId).ToList();
                var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                  join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                  join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                  join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                  where eqIDs.Contains(d.EqId) && b.DigitalEntityParamTypeId == eqParamTypeId && d.IsEnable == true
                                  select new
                                  {
                                      d.EqId,
                                      a.DigitalEntityId,
                                      d.EqCode,
                                      d.EqName,
                                      a.ParamId,
                                      c.ParamCode,
                                      c.ParamName,
                                      a.TagId
                                  }).ToList();

                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                var tagIds = paramItems.Select(a => a.TagId).Distinct().ToList();
                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                var results = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => tagIds.Contains(a.tagid) && a.timestamp >= beginDateTime && a.timestamp <= endDateTime && a.tagvalue == targetParamValue)
                    .Select(a => new TagValueDto
                    {
                        TagId = a.tagid,
                        TagValue = a.tagvalue,
                        Timestamp = a.timestamp,
                    })
                    .ToList();

                var countsByTagId = results
                    .GroupBy(a => a.TagId)
                    .ToDictionary(g => g.Key, g => g.Count());

                var tagValueToCounts = new List<TagValueToCountDto>(countsByTagId.Count);
                foreach (var kv in countsByTagId)
                {
                    tagValueToCounts.Add(new TagValueToCountDto
                    {
                        TagId = kv.Key,
                        TagValue = targetParamValue,
                        Count = kv.Value,
                    });
                }

                return tagValueToCounts;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<TagValueToTimeDto> GetEqParamToTimeData(int eqId, int eqParamTypeId, string targetParamValue, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var eqQuery = eqId == 0
                    ? _DbContext.Eq.AsNoTracking().Where(a => a.IsEnable == true)
                    : _DbContext.Eq.AsNoTracking().Where(a => a.EqId == eqId && a.IsEnable == true);

                var eqs = eqQuery.ToList();
                var eqIds = eqs.Select(a => a.EqId).ToList();

                var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                  join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                  join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                  join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                  where eqIds.Contains(d.EqId) && b.DigitalEntityParamTypeId == eqParamTypeId && d.IsEnable == true
                                  select new
                                  {
                                      d.EqId,
                                      a.DigitalEntityId,
                                      d.EqCode,
                                      d.EqName,
                                      a.ParamId,
                                      c.ParamCode,
                                      c.ParamName,
                                      a.TagId
                                  }).ToList();

                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                var tagIds = paramItems.Select(a => a.TagId).Distinct().ToList();
                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                var results = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => tagIds.Contains(a.tagid) && a.timestamp >= beginDateTime && a.timestamp <= endDateTime)
                    .Select(a => new TagValueDto
                    {
                        TagId = a.tagid,
                        TagValue = a.tagvalue,
                        Timestamp = a.timestamp,
                    })
                    .ToList();

                var sortedByTag = results
                    .GroupBy(a => a.TagId)
                    .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Timestamp).ToList());

                var tagValueToTimes = new List<TagValueToTimeDto>();
                foreach (var eq in eqs)
                {
                    var eqTagIds = paramItems.Where(p => p.EqId == eq.EqId).Select(p => p.TagId).ToHashSet();
                    foreach (var tagId in eqTagIds)
                    {
                        if (!sortedByTag.TryGetValue(tagId, out var rows))
                            continue;

                        for (var i = 0; i < rows.Count; i++)
                        {
                            var row = rows[i];
                            if (row.TagValue != targetParamValue)
                                continue;

                            DateTime? endtime = null;
                            for (var j = i + 1; j < rows.Count; j++)
                            {
                                if (rows[j].TagValue != row.TagValue)
                                {
                                    endtime = rows[j].Timestamp;
                                    break;
                                }
                            }

                            tagValueToTimes.Add(new TagValueToTimeDto
                            {
                                TagId = row.TagId,
                                TagValue = row.TagValue,
                                BeginTime = row.Timestamp.ToLocalTime(),
                                EndTime = endtime,
                            });
                        }
                    }
                }

                return tagValueToTimes;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<EqStatusConcatDto> GetEqStatusConcatList(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var statsBegin = DateOnly.FromDateTime(beginDateTime);
                var statsEnd = DateOnly.FromDateTime(endDateTime);
                var query = from a in _DbContext.EqStatusConcat.AsNoTracking()
                            where a.EqId == eqId && a.StatsDate >= statsBegin && a.StatsDate <= statsEnd
                            select new EqStatusConcatDto
                            {
                                Id = a.Id,
                                EqId = a.EqId,
                                StatsDate = a.StatsDate,
                                EqStatus = a.EqStatus,
                                PeriodBeginDt = a.PeriodBeginDt,
                                PeriodEndDt = a.PeriodEndDt
                            };

                return query.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<EqParamItemDto> GetEqParamsChangedData(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var eqQuery = eqId <= 0
                    ? _DbContext.Eq.AsNoTracking().Where(a => a.IsEnable == true)
                    : _DbContext.Eq.AsNoTracking().Where(a => a.IsEnable == true && a.EqId == eqId);

                var eqs = eqQuery.ToList();
                var eqIds = eqs.Select(a => a.EqId).ToHashSet();

                var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                  join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                  join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                  join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                  where eqIds.Contains(d.EqId) && b.DigitalEntityParamTypeId == eqParamTypeId && d.IsEnable == true
                                  select new
                                  {
                                      d.EqId,
                                      d.EqCode,
                                      d.EqName,
                                      a.DigitalEntityId,
                                      a.ParamId,
                                      c.ParamCode,
                                      c.ParamName,
                                      a.TagId
                                  }).ToList();

                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                var tagIds = paramItems.Select(a => a.TagId).Distinct().ToList();
                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();

                var paramByTag = paramItems.ToLookup(p => p.TagId);

                var results = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => tagIds.Contains(a.tagid) && a.timestamp > beginDateTime && a.timestamp < endDateTime)
                    .OrderBy(a => a.timestamp)
                    .ToList();

                var eqParamItems = new List<EqParamItemDto>();
                var seen = new HashSet<(int EqId, int TagId, string TagValue)>();
                foreach (var result in results)
                {
                    foreach (var param in paramByTag[result.tagid])
                    {
                        if (!eqIds.Contains(param.EqId))
                            continue;

                        var key = (param.EqId, result.tagid, result.tagvalue ?? string.Empty);
                        if (!seen.Add(key))
                            continue;

                        eqParamItems.Add(new EqParamItemDto()
                        {
                            EqId = param.EqId,
                            EqCode = param.EqCode,
                            EqName = param.EqName,
                            ParamId = param.ParamId,
                            ParamCode = param.ParamCode,
                            ParamName = param.ParamName,
                            TagId = param.TagId,
                            TagName = "",
                            TagFullName = "",
                            TagValue = result.tagvalue,
                            LastUpdateTime = result.timestamp.ToLocalTime(),
                        });
                    }
                }

                return eqParamItems;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 参数变更记录分页列表：按车间/设备/参数可选筛选，时间窗内 ts_tag_orig 连续值变化记一条。
        /// </summary>
        public QueryResult<EqParamItemDto> GetEqParamChangeRecordList(QueryCondition queryCondition)
        {
            try
            {
                var filters = queryCondition?.FilterConditions ?? new List<QueryFilter>();
                var areaId = TryGetFilterInt(filters, "AreaId");
                var eqId = TryGetFilterInt(filters, "EqId");
                var paramId = TryGetFilterInt(filters, "ParamId");

                if (!TryGetFilterDateTime(filters, "BeginDateTime", out var beginDateTime)
                    || !TryGetFilterDateTime(filters, "EndDateTime", out var endDateTime))
                {
                    throw new BusinessException("请选择开始时间和结束时间");
                }
                if (endDateTime < beginDateTime)
                    (beginDateTime, endDateTime) = (endDateTime, beginDateTime);

                // 设备范围：启用设备，可选按 EqId / AreaId（经工作单元→生产中心→区域）
                var eqRows = (
                    from eq in _DbContext.Eq.AsNoTracking()
                    join asgmt in _DbContext.EqUnitAsgmt.AsNoTracking() on eq.EqId equals asgmt.EqId into asgmtTemp
                    from asgmt in asgmtTemp.DefaultIfEmpty()
                    join wu in _DbContext.WorkUnit.AsNoTracking() on asgmt.WorkUnitId equals wu.WorkUnitId into wuTemp
                    from wu in wuTemp.DefaultIfEmpty()
                    join wc in _DbContext.WorkCenter.AsNoTracking() on wu.WorkCenterId equals wc.WorkCenterId into wcTemp
                    from wc in wcTemp.DefaultIfEmpty()
                    where eq.IsEnable == true
                          && (!eqId.HasValue || eqId.Value <= 0 || eq.EqId == eqId.Value)
                          && (!areaId.HasValue || areaId.Value <= 0 || (wc != null && wc.AreaId == areaId.Value))
                    select new { eq.EqId, eq.EqCode, eq.EqName, eq.DigitalEntityId }
                ).ToList();

                var eqMap = eqRows
                    .GroupBy(x => x.EqId)
                    .ToDictionary(g => g.Key, g => g.First());
                var eqIds = eqMap.Keys.ToHashSet();
                if (eqIds.Count == 0)
                {
                    return EmptyEqParamPage(queryCondition?.PageCondition);
                }

                // 仅设定参数（DigitalEntityParamTypeCode = Setting），与报警页按 Code 识别一致
                var paramQuery =
                    from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                    join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                    join t in _DbContext.DigitalEntityParamType.AsNoTracking() on b.DigitalEntityParamTypeId equals t.DigitalEntityParamTypeId
                    join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                    join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                    where eqIds.Contains(d.EqId)
                          && a.TagId > 0
                          && t.DigitalEntityParamTypeCode == "Setting"
                    select new
                    {
                        d.EqId,
                        d.EqCode,
                        d.EqName,
                        a.ParamId,
                        c.ParamCode,
                        c.ParamName,
                        a.TagId
                    };
                if (paramId.HasValue && paramId.Value > 0)
                    paramQuery = paramQuery.Where(a => a.ParamId == paramId.Value);

                var paramItems = paramQuery
                    .ToList()
                    .GroupBy(a => (a.EqId, a.ParamId, a.TagId))
                    .Select(g => g.First())
                    .ToList();
                if (paramItems.Count == 0)
                    return EmptyEqParamPage(queryCondition?.PageCondition);

                var tagIds = paramItems.Select(a => a.TagId).Distinct().ToList();
                var utcBegin = beginDateTime.ToUniversalTime();
                var utcEnd = endDateTime.ToUniversalTime();

                var tagRows = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => tagIds.Contains(a.tagid) && a.timestamp >= utcBegin && a.timestamp <= utcEnd)
                    .OrderBy(a => a.timestamp)
                    .Select(a => new { a.tagid, a.tagvalue, a.timestamp })
                    .ToList();

                var paramByTag = paramItems.ToLookup(p => p.TagId);
                var allRows = new List<EqParamItemDto>();
                var lastValueByKey = new Dictionary<(int EqId, int TagId), string>();

                foreach (var row in tagRows)
                {
                    foreach (var param in paramByTag[row.tagid])
                    {
                        if (!eqIds.Contains(param.EqId))
                            continue;

                        var key = (param.EqId, row.tagid);
                        var value = row.tagvalue ?? string.Empty;
                        if (lastValueByKey.TryGetValue(key, out var prev) && prev == value)
                            continue;
                        lastValueByKey[key] = value;

                        allRows.Add(new EqParamItemDto
                        {
                            EqId = param.EqId,
                            EqCode = param.EqCode,
                            EqName = param.EqName,
                            ParamId = param.ParamId,
                            ParamCode = param.ParamCode,
                            ParamName = param.ParamName,
                            TagId = param.TagId,
                            TagName = "",
                            TagFullName = "",
                            TagValue = row.tagvalue,
                            LastUpdateTime = row.timestamp.ToLocalTime(),
                        });
                    }
                }

                // 先设备编码升序，再变更时间降序（内存排序，不走 queryCondition.SortConditions）
                allRows = allRows
                    .OrderBy(a => a.EqCode)
                    .ThenByDescending(a => a.LastUpdateTime)
                    .ThenBy(a => a.ParamName)
                    .ToList();

                return PageEqParamList(allRows, queryCondition?.PageCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private static QueryResult<EqParamItemDto> EmptyEqParamPage(QueryPager pager)
        {
            return new QueryResult<EqParamItemDto>
            {
                Collection = new List<EqParamItemDto>(),
                TotalCount = 0,
                PageNumber = pager != null && pager.PageIndex > 0 ? pager.PageIndex : 1,
                PageSize = pager != null ? pager.PageSize : 0,
                PageCount = 0
            };
        }

        private static QueryResult<EqParamItemDto> PageEqParamList(List<EqParamItemDto> allRows, QueryPager pager)
        {
            var total = allRows.Count;
            if (pager == null || pager.PageSize <= 0)
            {
                return new QueryResult<EqParamItemDto>
                {
                    Collection = allRows,
                    TotalCount = total,
                    PageNumber = 1,
                    PageSize = total,
                    PageCount = total == 0 ? 0 : 1
                };
            }

            var pageSize = pager.PageSize;
            var pageCount = (int)Math.Ceiling(total / (double)pageSize);
            var pageIndex = pager.PageIndex < 1 ? 1 : pager.PageIndex;
            if (pageCount > 0 && pageIndex > pageCount)
                pageIndex = pageCount;

            var pageRows = allRows.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return new QueryResult<EqParamItemDto>
            {
                Collection = pageRows,
                TotalCount = total,
                PageNumber = pageIndex,
                PageSize = pageSize,
                PageCount = pageCount
            };
        }

        /// <summary>
        /// 设备报警分析汇总：按日趋势、设备次数 TOP10、报警类型 TOP8。
        /// </summary>
        public EqAlarmAnalysisDto GetEqAlarmAnalysis(QueryCondition queryCondition)
        {
            try
            {
                if (!TryParseEqAlarmFilters(queryCondition, out var beginDateTime, out var endDateTime, out var areaId, out var workCenterId))
                    throw new BusinessException("请选择开始时间和结束时间");

                var events = BuildEqAlarmEvents(beginDateTime, endDateTime, areaId, workCenterId);
                var analysis = new EqAlarmAnalysisDto { TotalCount = events.Count };

                var beginDay = beginDateTime.Date;
                var endDay = endDateTime.Date;
                var countByDay = events
                    .GroupBy(a => a.Timestamp.Date)
                    .ToDictionary(g => g.Key, g => g.Count());
                for (var day = beginDay; day <= endDay; day = day.AddDays(1))
                {
                    countByDay.TryGetValue(day, out var cnt);
                    analysis.Trend.Add(new EqAlarmTrendPointDto
                    {
                        Date = day.ToString("yyyy-MM-dd"),
                        Label = day.ToString("MM/dd"),
                        Count = cnt
                    });
                }

                analysis.EqRankTop10 = events
                    .GroupBy(a => a.EqId)
                    .Select(g =>
                    {
                        var first = g.First();
                        return new EqAlarmRankItemDto
                        {
                            EqId = g.Key,
                            EqCode = first.EqCode,
                            EqName = first.EqName,
                            Count = g.Count()
                        };
                    })
                    .OrderByDescending(a => a.Count)
                    .ThenBy(a => a.EqCode)
                    .Take(10)
                    .ToList();

                var total = events.Count;
                analysis.TypeTop8 = events
                    .GroupBy(a => string.IsNullOrWhiteSpace(a.ParamName) ? (a.ParamCode ?? "") : a.ParamName)
                    .Select(g => new EqAlarmTypeItemDto
                    {
                        ParamName = string.IsNullOrWhiteSpace(g.Key) ? "-" : g.Key,
                        Count = g.Count(),
                        Percent = total <= 0
                            ? 0
                            : Math.Round((decimal)g.Count() * 1000m / total) / 10m
                    })
                    .OrderByDescending(a => a.Count)
                    .ThenBy(a => a.ParamName)
                    .Take(8)
                    .ToList();

                return analysis;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 设备报警明细分页（时间倒序）。
        /// </summary>
        public QueryResult<EqAlarmDto> GetEqAlarmDetailList(QueryCondition queryCondition)
        {
            try
            {
                if (!TryParseEqAlarmFilters(queryCondition, out var beginDateTime, out var endDateTime, out var areaId, out var workCenterId))
                    throw new BusinessException("请选择开始时间和结束时间");

                var events = BuildEqAlarmEvents(beginDateTime, endDateTime, areaId, workCenterId)
                    .OrderByDescending(a => a.Timestamp)
                    .ThenBy(a => a.EqCode)
                    .ThenBy(a => a.ParamName)
                    .ToList();

                return PageEqAlarmList(events, queryCondition?.PageCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private bool TryParseEqAlarmFilters(
            QueryCondition queryCondition,
            out DateTime beginDateTime,
            out DateTime endDateTime,
            out int? areaId,
            out int? workCenterId)
        {
            beginDateTime = default;
            endDateTime = default;
            areaId = null;
            workCenterId = null;

            var filters = queryCondition?.FilterConditions ?? new List<QueryFilter>();
            if (!TryGetFilterDateTime(filters, "BeginDateTime", out beginDateTime)
                || !TryGetFilterDateTime(filters, "EndDateTime", out endDateTime))
            {
                return false;
            }

            if (endDateTime < beginDateTime)
                (beginDateTime, endDateTime) = (endDateTime, beginDateTime);

            areaId = TryGetFilterInt(filters, "AreaId");
            workCenterId = TryGetFilterInt(filters, "WorkCenterId");
            return true;
        }

        /// <summary>
        /// 报警参数在区间内每次由未报警变为报警的时间点。
        /// 参数类型按 DigitalEntityParamTypeCode = Alarming 识别（不写死类型 Id）。
        /// WorkCenterId 优先于 AreaId；都未传则取全部启用设备。
        /// </summary>
        private List<EqAlarmDto> BuildEqAlarmEvents(DateTime beginDateTime, DateTime endDateTime, int? areaId, int? workCenterId)
        {
            List<int> eqIds;
            if (workCenterId.HasValue && workCenterId.Value > 0)
            {
                eqIds = (
                    from a in _DbContext.EqUnitAsgmt.AsNoTracking()
                    join b in _DbContext.WorkUnit.AsNoTracking() on a.WorkUnitId equals b.WorkUnitId
                    join c in _DbContext.Eq.AsNoTracking() on a.EqId equals c.EqId
                    where b.WorkCenterId == workCenterId.Value && c.IsEnable == true
                    select c.EqId
                ).Distinct().ToList();
            }
            else if (areaId.HasValue && areaId.Value > 0)
            {
                eqIds = (
                    from a in _DbContext.EqUnitAsgmt.AsNoTracking()
                    join b in _DbContext.WorkUnit.AsNoTracking() on a.WorkUnitId equals b.WorkUnitId
                    join wc in _DbContext.WorkCenter.AsNoTracking() on b.WorkCenterId equals wc.WorkCenterId
                    join c in _DbContext.Eq.AsNoTracking() on a.EqId equals c.EqId
                    where wc.AreaId == areaId.Value && c.IsEnable == true
                    select c.EqId
                ).Distinct().ToList();
            }
            else
            {
                eqIds = _DbContext.Eq.AsNoTracking()
                    .Where(a => a.IsEnable == true)
                    .Select(a => a.EqId)
                    .ToList();
            }

            if (eqIds.Count == 0)
                return new List<EqAlarmDto>();

            var paramItems = (
                from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                join t in _DbContext.DigitalEntityParamType.AsNoTracking() on b.DigitalEntityParamTypeId equals t.DigitalEntityParamTypeId
                join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                where eqIds.Contains(d.EqId)
                      && t.DigitalEntityParamTypeCode == "Alarming"
                      && d.IsEnable == true
                      && a.TagId > 0
                select new
                {
                    d.EqId,
                    d.EqCode,
                    d.EqName,
                    a.ParamId,
                    c.ParamCode,
                    c.ParamName,
                    a.TagId
                }
            ).ToList();

            paramItems = paramItems
                .GroupBy(a => (a.EqId, a.ParamId))
                .Select(g => g.First())
                .ToList();
            if (paramItems.Count == 0)
                return new List<EqAlarmDto>();

            var beginUtc = beginDateTime.ToUniversalTime();
            var endUtc = endDateTime.ToUniversalTime();
            var tagIds = paramItems.Select(a => a.TagId).Distinct().ToList();
            var priorByTag = ReadAlarmValueBefore(tagIds, beginUtc);

            var samples = _DbContext.ts_tag_orig.AsNoTracking()
                .Where(a => tagIds.Contains(a.tagid) && a.timestamp >= beginUtc && a.timestamp <= endUtc)
                .OrderBy(a => a.timestamp)
                .Select(a => new { a.tagid, a.tagvalue, a.timestamp })
                .ToList()
                .GroupBy(a => a.tagid)
                .ToDictionary(g => g.Key, g => g.ToList());

            var result = new List<EqAlarmDto>();
            foreach (var param in paramItems)
            {
                if (!samples.TryGetValue(param.TagId, out var series) || series.Count == 0)
                    continue;

                priorByTag.TryGetValue(param.TagId, out var previous);
                foreach (var point in series)
                {
                    if (IsAlarmActive(point.tagvalue) && !IsAlarmActive(previous))
                    {
                        result.Add(new EqAlarmDto
                        {
                            EqId = param.EqId,
                            EqCode = param.EqCode,
                            EqName = param.EqName,
                            TagId = param.TagId,
                            ParamId = param.ParamId,
                            ParamCode = param.ParamCode,
                            ParamName = param.ParamName,
                            TagValue = ReadAlarmNumber(point.tagvalue),
                            Timestamp = point.timestamp.ToLocalTime()
                        });
                    }

                    previous = point.tagvalue;
                }
            }

            return result;
        }

        /// <summary>
        /// 每个 Tag 在开始时间之前的最后一条值，用来判断区间内第一条是不是新发生的报警。
        /// </summary>
        private Dictionary<int, string> ReadAlarmValueBefore(List<int> tagIds, DateTime beginUtc)
        {
            if (tagIds == null || tagIds.Count == 0)
                return new Dictionary<int, string>();

            var queryInputs = tagIds.Select(tagId => new { TargetTagId = tagId }).ToList();
            var jsonInput = System.Text.Json.JsonSerializer.Serialize(queryInputs);
            const string sql = @"
                            SELECT
                                input.""TargetTagId"" AS ""TagId"",
                                data.tagvalue AS ""TagValue""
                            FROM jsonb_to_recordset(@p0::jsonb) AS input(""TargetTagId"" int)
                            LEFT JOIN LATERAL (
                                SELECT tagvalue
                                FROM ts_tag_orig
                                WHERE tagid = input.""TargetTagId""
                                    AND timestamp < @p1
                                ORDER BY timestamp DESC
                                LIMIT 1
                            ) data ON true;";

            var rows = _DbContext.Database.SqlQueryRaw<EqAlarmPriorValue>(sql, jsonInput, beginUtc).ToList();
            var priorByTag = new Dictionary<int, string>();
            foreach (var row in rows)
            {
                if (string.IsNullOrEmpty(row.TagValue) || priorByTag.ContainsKey(row.TagId))
                    continue;
                priorByTag[row.TagId] = row.TagValue;
            }

            return priorByTag;
        }

        private static bool IsAlarmActive(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            var text = value.Trim();
            if (text.Equals("true", StringComparison.OrdinalIgnoreCase))
                return true;
            if (text.Equals("false", StringComparison.OrdinalIgnoreCase))
                return false;
            if (decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var number))
                return number != 0;

            return false;
        }

        private static decimal ReadAlarmNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;

            var text = value.Trim();
            if (text.Equals("true", StringComparison.OrdinalIgnoreCase))
                return 1;
            if (decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var number))
                return number;

            return 1;
        }

        private static QueryResult<EqAlarmDto> PageEqAlarmList(List<EqAlarmDto> allRows, QueryPager pager)
        {
            var total = allRows.Count;
            if (pager == null || pager.PageSize <= 0)
            {
                return new QueryResult<EqAlarmDto>
                {
                    Collection = allRows,
                    TotalCount = total,
                    PageNumber = 1,
                    PageSize = total,
                    PageCount = total == 0 ? 0 : 1
                };
            }

            var pageSize = pager.PageSize;
            var pageCount = (int)Math.Ceiling(total / (double)pageSize);
            var pageIndex = pager.PageIndex < 1 ? 1 : pager.PageIndex;
            if (pageCount > 0 && pageIndex > pageCount)
                pageIndex = pageCount;

            var pageRows = allRows.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return new QueryResult<EqAlarmDto>
            {
                Collection = pageRows,
                TotalCount = total,
                PageNumber = pageIndex,
                PageSize = pageSize,
                PageCount = pageCount
            };
        }

        private static string TryGetFilterString(List<QueryFilter> filters, string fieldName)
        {
            var f = filters?.FirstOrDefault(x =>
                x != null && string.Equals(x.FieldName, fieldName, StringComparison.OrdinalIgnoreCase));
            return f?.FieldValues?.FirstOrDefault();
        }

        private static int? TryGetFilterInt(List<QueryFilter> filters, string fieldName)
        {
            var raw = TryGetFilterString(filters, fieldName);
            if (string.IsNullOrWhiteSpace(raw)) return null;
            return int.TryParse(raw, out var v) ? v : null;
        }

        private static bool TryGetFilterDateTime(List<QueryFilter> filters, string fieldName, out DateTime value)
        {
            value = default;
            var raw = TryGetFilterString(filters, fieldName);
            if (string.IsNullOrWhiteSpace(raw)) return false;
            return DateTime.TryParse(raw, out value);
        }

        #endregion

        #endregion

        #region StorageZone

        public void CreateStorageZone(StorageZoneDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new StorageZone()
                    {
                        StorageZoneId = 0,
                        AreaId = entity.AreaId,
                        StorageZoneCode = entity.StorageZoneCode,
                        StorageZoneName = entity.StorageZoneName,
                        HasStorageUnit = entity.HasStorageUnit,
                        Memo = entity.Memo ?? "",
                        StorageType = entity.StorageType
                    };
                    _DbContext.StorageZone.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.HasStorageUnit == false)
                    {
                        var unit = new StorageUnit()
                        {
                            StorageUnitId = 0,
                            StorageZoneId = model.StorageZoneId,
                            StorageUnitName = "",
                            StorageRowCount = 1,
                            StorageColCount = 1,
                            Depth = 0,
                            Width = 0,
                            Height = 0,
                            Memo = "",
                        };

                        var storageCell = new StorageCell()
                        {
                            StorageCellId = 0,
                            StorageUnitId = unit.StorageUnitId,
                            StorageCellName = "",
                            StorageTopIndex = 1,
                            StorageLeftIndex = 1,
                            StorageRightIndex = 1,
                            StorageBottomIndex = 1,
                        };
                        unit.StorageCell.Add(storageCell);

                        _DbContext.StorageUnit.Add(unit);
                        _DbContext.SaveChanges();
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateStorageZone(StorageZoneDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.StorageZone.FirstOrDefault(a => a.StorageZoneId == entity.StorageZoneId);
                    if (model == null)
                        throw new BusinessException("存储区域不存在，请检查");

                    model.AreaId = entity.AreaId;
                    model.StorageZoneCode = entity.StorageZoneCode;
                    model.StorageZoneName = entity.StorageZoneName;
                    model.Memo = entity.Memo;
                    model.StorageType = entity.StorageType;
                    _DbContext.SaveChanges();

                    if (model.HasStorageUnit == true)
                    {
                        if (entity.HasStorageUnit == false)
                        {
                            model.HasStorageUnit = entity.HasStorageUnit;
                            _DbContext.SaveChanges();

                            if (_DbContext.StorageUnit.Any(x => x.StorageZoneId == entity.StorageZoneId))
                                throw new BusinessException("存储单元不存在，请检查");

                            var unit = new StorageUnit()
                            {
                                StorageUnitId = 0,
                                StorageZoneId = entity.StorageZoneId,
                                StorageUnitName = "",
                                StorageRowCount = 1,
                                StorageColCount = 1,
                                Depth = 0,
                                Width = 0,
                                Height = 0,
                                Memo = "",
                            };

                            var storageCell = new StorageCell()
                            {
                                StorageCellId = 0,
                                StorageUnitId = unit.StorageUnitId,
                                StorageCellName = "",
                                StorageTopIndex = 1,
                                StorageLeftIndex = 1,
                                StorageRightIndex = 1,
                                StorageBottomIndex = 1,
                            };
                            unit.StorageCell.Add(storageCell);

                            _DbContext.StorageUnit.Add(unit);
                            _DbContext.SaveChanges();
                        }
                    }
                    else
                    {
                        if (entity.HasStorageUnit == true)
                        {
                            model.HasStorageUnit = entity.HasStorageUnit;
                            _DbContext.SaveChanges();

                            var storageUnitIDs = _DbContext.StorageUnit.Where(x => x.StorageZoneId == entity.StorageZoneId).Select(x => x.StorageUnitId).ToList();

                            _DbContext.StorageCell.RemoveRange(_DbContext.StorageCell.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                            _DbContext.SaveChanges();
                            _DbContext.StorageUnit.RemoveRange(_DbContext.StorageUnit.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                            _DbContext.SaveChanges();
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteStorageZoneById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.StorageZone.Find(id);
                    if (model == null)
                        throw new BusinessException("存储区域不存在，请检查");

                    if (model.HasStorageUnit == false)
                    {
                        var storageUnitIDs = _DbContext.StorageUnit.Where(x => x.StorageZoneId == id).Select(x => x.StorageUnitId).ToList();

                        _DbContext.StorageCell.RemoveRange(_DbContext.StorageCell.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                        _DbContext.SaveChanges();
                        _DbContext.StorageUnit.RemoveRange(_DbContext.StorageUnit.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                        _DbContext.SaveChanges();
                    }
                    else
                    {
                        if (_DbContext.StorageUnit.Any(x => x.StorageZoneId == id))
                            throw new BusinessException("ģ�ֿ߲����Ѵ��ڻ�λ������ɾ����λ��");
                    }

                    _DbContext.StorageZone.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public StorageZoneDto GetStorageZoneById(int id)
        {
            try
            {
                var query = from a in _DbContext.StorageZone.Include(m => m.Area)
                            where a.StorageZoneId == id
                            select new StorageZoneDto
                            {
                                StorageZoneId = a.StorageZoneId,
                                AreaId = a.AreaId,
                                AreaName = a.Area.AreaName,
                                StorageZoneCode = a.StorageZoneCode,
                                StorageZoneName = a.StorageZoneName,
                                HasStorageUnit = a.HasStorageUnit,
                                Memo = a.Memo,
                                StorageType = a.StorageType
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("未找到记录.");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<StorageZoneDto> GetStorageZoneList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.StorageZone.Include(m => m.Area)
                            select new StorageZoneDto
                            {
                                StorageZoneId = a.StorageZoneId,
                                AreaId = a.AreaId,
                                AreaName = a.Area.AreaName,
                                StorageZoneCode = a.StorageZoneCode,
                                StorageZoneName = a.StorageZoneName,
                                HasStorageUnit = a.HasStorageUnit,
                                Memo = a.Memo,
                                StorageType = a.StorageType
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region StorageUnit

        public void CreateStorageUnit(StorageUnitDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (_DbContext.StorageUnit.Any(m => m.StorageUnitName == entity.StorageUnitName && m.StorageZoneId == entity.StorageZoneId))
                        throw new BusinessException("存储单元名称不能重复！");

                    var model = new StorageUnit()
                    {
                        StorageUnitId = 0,
                        StorageZoneId = entity.StorageZoneId,
                        StorageUnitName = entity.StorageUnitName,
                        StorageRowCount = entity.StorageRowCount,
                        StorageColCount = entity.StorageColCount,
                        Depth = entity.Depth,
                        Width = entity.Width,
                        Height = entity.Height,
                        Memo = entity.Memo ?? "",
                    };

                    if (entity.StorageCell != null && entity.StorageCell.Count > 0)
                    {
                        foreach (var item in entity.StorageCell)
                        {
                            if (_DbContext.StorageCell.Any(m => m.StorageCellName == item.StorageCellName))
                                throw new BusinessException("存储单元格名称不能重复！");
                            var storageCell = new StorageCell()
                            {
                                StorageCellId = 0,
                                StorageUnitId = model.StorageUnitId,
                                StorageCellName = item.StorageCellName,
                                StorageTopIndex = item.StorageTopIndex,
                                StorageLeftIndex = item.StorageLeftIndex,
                                StorageRightIndex = item.StorageRightIndex,
                                StorageBottomIndex = item.StorageBottomIndex
                            };

                            model.StorageCell.Add(storageCell);
                        }
                    }

                    _DbContext.StorageUnit.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateStorageUnit(StorageUnitDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.StorageUnit
                        .Include(a => a.StorageCell)
                        .FirstOrDefault(a => a.StorageUnitId == entity.StorageUnitId);
                    if (model == null)
                        throw new BusinessException("未找到记录.");

                    if (_DbContext.StorageUnit.Any(m => m.StorageUnitName == entity.StorageUnitName && m.StorageZoneId == entity.StorageZoneId && m.StorageUnitId != entity.StorageUnitId))
                        throw new BusinessException("存储单元名称不能重复！");

                    model.StorageZoneId = entity.StorageZoneId;
                    model.StorageUnitName = entity.StorageUnitName;
                    model.StorageRowCount = entity.StorageRowCount;
                    model.StorageColCount = entity.StorageColCount;
                    model.Width = entity.Width;
                    model.Depth = entity.Depth;
                    model.Height = entity.Height;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    foreach (var itemOld in model.StorageCell)
                    {
                        if (!entity.StorageCell.Any(m => m.StorageCellId == itemOld.StorageCellId))
                        {
                            _DbContext.StorageCell.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.StorageCell != null && entity.StorageCell.Count > 0)
                    {
                        foreach (var item in entity.StorageCell)
                        {
                            if (_DbContext.StorageCell.Any(m => m.StorageCellName == item.StorageCellName && m.StorageCellId != item.StorageCellId))
                                throw new BusinessException("存储单元格名称不能重复！");
                            var storageCell = model.StorageCell.FirstOrDefault(m => m.StorageCellId == item.StorageCellId);
                            if (storageCell == null)
                            {
                                var cell = new StorageCell()
                                {
                                    StorageCellId = 0,
                                    StorageUnitId = model.StorageUnitId,
                                    StorageCellName = item.StorageCellName,
                                    StorageTopIndex = item.StorageTopIndex,
                                    StorageLeftIndex = item.StorageLeftIndex,
                                    StorageRightIndex = item.StorageRightIndex,
                                    StorageBottomIndex = item.StorageBottomIndex
                                };

                                model.StorageCell.Add(cell);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                storageCell.StorageCellName = item.StorageCellName;
                                storageCell.StorageTopIndex = item.StorageTopIndex;
                                storageCell.StorageLeftIndex = item.StorageLeftIndex;
                                storageCell.StorageRightIndex = item.StorageRightIndex;
                                storageCell.StorageBottomIndex = item.StorageBottomIndex;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteStorageUnitById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.StorageUnit.Find(id);
                    if (model == null)
                        throw new BusinessException("设备不存在，请检查");

                    _DbContext.StorageCell.RemoveRange(_DbContext.StorageCell.Where(a => a.StorageUnitId == model.StorageUnitId));
                    _DbContext.SaveChanges();

                    _DbContext.StorageUnit.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public StorageUnitDto GetStorageUnitById(int id)
        {
            try
            {
                var query = from a in _DbContext.StorageUnit
                            where a.StorageUnitId == id
                            select new StorageUnitDto
                            {
                                StorageUnitId = a.StorageUnitId,
                                StorageZoneId = a.StorageZoneId,
                                StorageUnitName = a.StorageUnitName,
                                StorageRowCount = a.StorageRowCount,
                                StorageColCount = a.StorageColCount,
                                Depth = a.Depth,
                                Width = a.Width,
                                Height = a.Height,
                                Memo = a.Memo,
                                StorageCell = (from ca in _DbContext.StorageCell
                                               where ca.StorageUnitId == a.StorageUnitId
                                               select new StorageCellDto
                                               {
                                                   StorageCellId = ca.StorageCellId,
                                                   StorageUnitId = ca.StorageUnitId,
                                                   StorageCellName = ca.StorageCellName,
                                                   StorageTopIndex = ca.StorageTopIndex,
                                                   StorageLeftIndex = ca.StorageLeftIndex,
                                                   StorageRightIndex = ca.StorageRightIndex,
                                                   StorageBottomIndex = ca.StorageBottomIndex,
                                               }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("未找到记录.");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<StorageUnitDto> GetStorageUnitList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.StorageUnit
                            select new StorageUnitDto
                            {
                                StorageUnitId = a.StorageUnitId,
                                StorageZoneId = a.StorageZoneId,
                                StorageUnitName = a.StorageUnitName,
                                StorageRowCount = a.StorageRowCount,
                                StorageColCount = a.StorageColCount,
                                Depth = a.Depth,
                                Width = a.Width,
                                Height = a.Height,
                                Memo = a.Memo,
                                StorageCell = (from ca in _DbContext.StorageCell
                                               where ca.StorageUnitId == a.StorageUnitId
                                               select new StorageCellDto
                                               {
                                                   StorageCellId = ca.StorageCellId,
                                                   StorageUnitId = ca.StorageUnitId,
                                                   StorageCellName = ca.StorageCellName,
                                                   StorageTopIndex = ca.StorageTopIndex,
                                                   StorageLeftIndex = ca.StorageLeftIndex,
                                                   StorageRightIndex = ca.StorageRightIndex,
                                                   StorageBottomIndex = ca.StorageBottomIndex,
                                               }).ToList(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }

    /// <summary>
    /// SqlQueryRaw 结果类型。LazyLoadingProxies 要求 public、非 sealed，属性 virtual。
    /// </summary>
    public class EqAlarmPriorValue
    {
        public virtual int TagId { get; set; }

        public virtual string TagValue { get; set; }
    }
}

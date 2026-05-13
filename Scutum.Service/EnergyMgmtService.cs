using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IService;
using Scutum.Exceptions;

namespace Scutum.Service
{
    public class EnergyMgmtService : IEnergyMgmtService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private Microsoft.Extensions.Hosting.IHostEnvironment _HostEnvironment;

        public EnergyMgmtService(ScutumContext context, IOptions<AppSettingArgs> settings, Microsoft.Extensions.Hosting.IHostEnvironment hostEnvironment)
        {
            _DbContext = context;
            _Appsetting = settings;
            _HostEnvironment = hostEnvironment;
        }

        #region Energy

        public List<string> GetEnergyImageList()
        {
            try
            {
                List<string> imageList = new List<string>();

                string folderPath = Path.Combine(_HostEnvironment.ContentRootPath, "Upload", "EnergyImage");

                var fileNames = Directory.EnumerateFiles(folderPath).Select(Path.GetFileName);

                foreach (string fileName in fileNames)
                {
                    imageList.Add(fileName);
                }

                return imageList;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<EnergyTmplDto> GetEnergyTmpl()
        {
            try
            {
                List<EnergyTmplDto> energyTmpls = new List<EnergyTmplDto>();

                var electricity = new EnergyTmplDto()
                {
                    EnergyCode = "Electricity",
                    EnergyName = "电",
                    EnergyImage = "Electricity.png",
                    EnergyUnitCode = "kW·h",
                    EnergyUnitName = "千瓦时",
                    ThermalExchangeRate = 0.1229m,
                    ThermalUnitCode = "kgce/kW·h",
                    ThermalUnitName = "千克标准煤/千瓦时",
                    Co2eqExchageRate = 1.0m,
                    Co2eqUnitCode = "kgCO₂e",
                    Co2eqUnitName = "kgCO₂e"
                };
                energyTmpls.Add(electricity);

                var water = new EnergyTmplDto()
                {
                    EnergyCode = "Water",
                    EnergyName = "水",
                    EnergyImage = "Water.png",
                    EnergyUnitCode = "m3",
                    EnergyUnitName = "立方米",
                    ThermalExchangeRate = 0.0875m,
                    ThermalUnitCode = "kgce/m3",
                    ThermalUnitName = "千克标准煤/立方米",
                    Co2eqExchageRate = 0.9m,
                    Co2eqUnitCode = "kgCO₂e",
                    Co2eqUnitName = "kgCO₂e"
                };
                energyTmpls.Add(water);

                return energyTmpls;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CreateEnergy(EnergyDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (_DbContext.Energy.Any(m => m.EnergyCode == entity.EnergyCode))
                        throw new BusinessException("Service.EnergyStage_DuplicateCode");

                    var model = new Energy()
                    {
                        EnergyId = 0,
                        EnergyCode = entity.EnergyCode,
                        EnergyName = entity.EnergyName,
                        EnergyImage = entity.EnergyImage,
                        EnergyUnitId = entity.EnergyUnitId,
                        ThermalExchangeRate = entity.ThermalExchangeRate,
                        ThermalUnitId = entity.ThermalUnitId,
                        Co2eqExchageRate = entity.Co2eqExchageRate,
                        Co2eqUnitId = entity.Co2eqUnitId,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.Energy.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateEnergy(EnergyDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Energy
                        .FirstOrDefault(a => a.EnergyId == entity.EnergyId);
                    if (model == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    //代码重复检查
                    if (_DbContext.Energy.Any(m => m.EnergyCode == entity.EnergyCode && m.EnergyId != entity.EnergyId))
                        throw new BusinessException("Service.EnergyStage_DuplicateCode");

                    model.EnergyCode = entity.EnergyCode;
                    model.EnergyName = entity.EnergyName;
                    model.EnergyUnitId = entity.EnergyUnitId;
                    model.EnergyImage = entity.EnergyImage;
                    model.ThermalExchangeRate = entity.ThermalExchangeRate;
                    model.ThermalUnitId = entity.ThermalUnitId;
                    model.Co2eqExchageRate = entity.Co2eqExchageRate;
                    model.Co2eqUnitId = entity.Co2eqUnitId;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteEnergyById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Energy.Find(id);
                    if (model == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    _DbContext.Energy.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EnergyDto GetEnergyById(int id)
        {
            try
            {
                var query = from a in _DbContext.Energy.AsNoTracking()
                            join b in _DbContext.Unit.AsNoTracking() on a.EnergyUnitId equals b.UnitId
                            join c in _DbContext.Unit.AsNoTracking() on a.ThermalUnitId equals c.UnitId
                            join d in _DbContext.Unit.AsNoTracking() on a.Co2eqUnitId equals d.UnitId
                            where a.EnergyId == id
                            select new EnergyDto
                            {
                                EnergyId = a.EnergyId,
                                EnergyCode = a.EnergyCode,
                                EnergyName = a.EnergyName,
                                EnergyUnitId = a.EnergyUnitId,
                                EnergyUnitCode = b.UnitCode,
                                EnergyUnitName = b.UnitName,
                                EnergyImage = a.EnergyImage,
                                ThermalExchangeRate = a.ThermalExchangeRate,
                                ThermalUnitId = a.ThermalUnitId,
                                ThermalUnitCode = c.UnitCode,
                                ThermalUnitName = c.UnitName,
                                Co2eqExchageRate = a.Co2eqExchageRate,
                                Co2eqUnitId = a.Co2eqUnitId,
                                Co2eqUnitCode = d.UnitCode,
                                Co2eqUnitName = d.UnitName,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.EnergyStage_RecordNotExist");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<EnergyDto> GetEnergyList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Energy.AsNoTracking()
                            join b in _DbContext.Unit.AsNoTracking() on a.EnergyUnitId equals b.UnitId
                            join c in _DbContext.Unit.AsNoTracking() on a.ThermalUnitId equals c.UnitId
                            join d in _DbContext.Unit.AsNoTracking() on a.Co2eqUnitId equals d.UnitId
                            select new EnergyDto
                            {
                                EnergyId = a.EnergyId,
                                EnergyCode = a.EnergyCode,
                                EnergyName = a.EnergyName,
                                EnergyUnitId = a.EnergyUnitId,
                                EnergyUnitCode = b.UnitCode,
                                EnergyUnitName = b.UnitName,
                                EnergyImage = a.EnergyImage,
                                ThermalExchangeRate = a.ThermalExchangeRate,
                                ThermalUnitId = a.ThermalUnitId,
                                ThermalUnitCode = c.UnitCode,
                                ThermalUnitName = c.UnitName,
                                Co2eqExchageRate = a.Co2eqExchageRate,
                                Co2eqUnitId = a.Co2eqUnitId,
                                Co2eqUnitCode = d.UnitCode,
                                Co2eqUnitName = d.UnitName,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region EnergyPriceProp

        public void CreateEnergyPriceProp(EnergyPricePropDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (!_DbContext.Energy.Any(m => m.EnergyId == entity.EnergyId))
                        throw new BusinessException("Service.EnergyStage_DuplicateCode");

                    //�����ظ����
                    if (_DbContext.EnergyPriceProp.Any(m => m.EnergyPricePropName == entity.EnergyPricePropName && m.EnergyId == entity.EnergyId))
                        throw new BusinessException("Service.EnergyStage_DuplicateCode");

                    var model = new EnergyPriceProp()
                    {
                        EnergyPricePropId = 0,
                        EnergyId = entity.EnergyId,
                        HasPricePeriod = entity.HasPricePeriod,
                        EnergyPricePropName = entity.EnergyPricePropName,
                        Description = entity.Description ?? ""
                    };

                    if (entity.EnergyPricePeriod != null && entity.EnergyPricePeriod.Count > 0)
                    {
                        foreach (var item in entity.EnergyPricePeriod)
                        {
                            model.EnergyPricePeriod.Add(new EnergyPricePeriod()
                            {
                                EnergyPricePeriodId = 0,
                                EnergyPricePropId = model.EnergyPricePropId,
                                StartTime = item.StartTime,
                                EndTime = item.EndTime
                            });
                        }
                    }

                    _DbContext.EnergyPriceProp.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateEnergyPriceProp(EnergyPricePropDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.EnergyPriceProp
                        .Include(a => a.EnergyPricePeriod)
                        .Include(a => a.EnergyPrice)
                        .FirstOrDefault(a => a.EnergyPricePropId == entity.EnergyPricePropId);

                    if (model == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    //�����ظ����
                    if (_DbContext.EnergyPriceProp.Any(m => m.EnergyPricePropName == entity.EnergyPricePropName && m.EnergyId == entity.EnergyId && m.EnergyPricePropId != entity.EnergyPricePropId))
                        throw new BusinessException("Service.EnergyStage_DuplicateCode");

                    model.EnergyId = entity.EnergyId;
                    model.HasPricePeriod = entity.HasPricePeriod;
                    model.EnergyPricePropName = entity.EnergyPricePropName;
                    model.Description = entity.Description;
                    _DbContext.SaveChanges();

                    //��Դ�۸�����
                    //�Ѿ���ϸΪĿ��ȡ��ɾ����ϸ
                    foreach (var itemOld in model.EnergyPricePeriod)
                    {
                        if (!entity.EnergyPricePeriod.Any(w => w.EnergyPricePeriodId == itemOld.EnergyPricePeriodId))
                        {
                            _DbContext.EnergyPricePeriod.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    //������ϸΪĿ��ִ�����������
                    if (entity.EnergyPricePeriod != null && entity.EnergyPricePeriod.Count > 0)
                    {
                        foreach (var item in entity.EnergyPricePeriod)
                        {
                            var period = model.EnergyPricePeriod.FirstOrDefault(w => w.EnergyPricePeriodId == item.EnergyPricePeriodId);
                            if (period == null)
                            {
                                var periodModel = new EnergyPricePeriod()
                                {
                                    EnergyPricePeriodId = 0,
                                    EnergyPricePropId = model.EnergyPricePropId,
                                    StartTime = item.StartTime,
                                    EndTime = item.EndTime,
                                };
                                model.EnergyPricePeriod.Add(periodModel);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                period.StartTime = item.StartTime;
                                period.EndTime = item.EndTime;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteEnergyPricePropById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.EnergyPriceProp.Find(id);
                    if (model == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    _DbContext.EnergyPrice.RemoveRange(_DbContext.EnergyPrice.Where(a => a.EnergyPricePropId == model.EnergyPricePropId));
                    _DbContext.SaveChanges();

                    _DbContext.EnergyPricePeriod.RemoveRange(_DbContext.EnergyPricePeriod.Where(a => a.EnergyPricePropId == model.EnergyPricePropId));
                    _DbContext.SaveChanges();

                    _DbContext.EnergyPriceProp.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EnergyPricePropDto GetEnergyPricePropById(int id)
        {
            try
            {
                var query = from a in _DbContext.EnergyPriceProp.AsNoTracking()
                            join b in _DbContext.Energy.AsNoTracking() on a.EnergyId equals b.EnergyId
                            where a.EnergyPricePropId == id
                            select new EnergyPricePropDto
                            {
                                EnergyPricePropId = a.EnergyPricePropId,
                                EnergyId = a.EnergyId,
                                EnergyCode = b.EnergyCode,
                                EnergyName = b.EnergyName,
                                HasPricePeriod = a.HasPricePeriod,
                                EnergyPricePropName = a.EnergyPricePropName,
                                Description = a.Description,
                                EnergyPricePeriod = (from aa in _DbContext.EnergyPricePeriod.AsNoTracking()
                                                     where aa.EnergyPricePropId == a.EnergyPricePropId
                                                     select new EnergyPricePeriodDto
                                                     {
                                                         EnergyPricePeriodId = aa.EnergyPricePeriodId,
                                                         EnergyPricePropId = aa.EnergyPricePropId,
                                                         StartTime = aa.StartTime,
                                                         EndTime = aa.EndTime,
                                                     }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.EnergyStage_RecordNotExist");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<EnergyPricePropDto> GetEnergyPricePropList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.EnergyPriceProp.AsNoTracking()
                            join b in _DbContext.Energy.AsNoTracking() on a.EnergyId equals b.EnergyId
                            select new EnergyPricePropDto
                            {
                                EnergyPricePropId = a.EnergyPricePropId,
                                EnergyId = a.EnergyId,
                                EnergyCode = b.EnergyCode,
                                EnergyName = b.EnergyName,
                                HasPricePeriod = a.HasPricePeriod,
                                EnergyPricePropName = a.EnergyPricePropName,
                                Description = a.Description,
                                EnergyPricePeriod = (from aa in _DbContext.EnergyPricePeriod.AsNoTracking()
                                                     where aa.EnergyPricePropId == a.EnergyPricePropId
                                                     select new EnergyPricePeriodDto
                                                     {
                                                         EnergyPricePeriodId = aa.EnergyPricePeriodId,
                                                         EnergyPricePropId = aa.EnergyPricePropId,
                                                         StartTime = aa.StartTime,
                                                         EndTime = aa.EndTime,
                                                     }).ToList(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region EnergyPrice

        public void CreateEnergyPrice(EnergyPriceDto entity)
        {
            try
            {
                if (!_DbContext.Energy.Any(m => m.EnergyId == entity.EnergyId))
                    throw new BusinessException("Service.EnergyStage_DuplicateCode");

                var model = new EnergyPrice()
                {
                    EnergyPriceId = 0,
                    EnergyId = entity.EnergyId,
                    SupplierId = entity.SupplierId,
                    EnergyPricePropId = entity.EnergyPricePropId,
                    Price = entity.Price,
                    Memo = entity.Memo ?? ""
                };

                _DbContext.EnergyPrice.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateEnergyPrice(EnergyPriceDto entity)
        {
            try
            {
                var model = _DbContext.EnergyPrice
                    .FirstOrDefault(a => a.EnergyPriceId == entity.EnergyPriceId);

                if (model == null)
                    throw new BusinessException("Service.EnergyStage_RecordNotExist");

                model.EnergyId = entity.EnergyId;
                model.SupplierId = entity.SupplierId;
                model.EnergyPricePropId = entity.EnergyPricePropId;
                model.Price = entity.Price;
                model.Memo = entity.Memo;

                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteEnergyPriceById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.EnergyPrice.Find(id);
                    if (model == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    _DbContext.EnergyPrice.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EnergyPriceDto GetEnergyPriceById(int id)
        {
            try
            {
                var query = from a in _DbContext.EnergyPrice.AsNoTracking()
                            join b in _DbContext.Energy.AsNoTracking() on a.EnergyId equals b.EnergyId
                            join c in _DbContext.Supplier.AsNoTracking() on a.SupplierId equals c.SupplierId
                            where a.EnergyPriceId == id
                            select new EnergyPriceDto
                            {
                                EnergyPriceId = a.EnergyPriceId,
                                EnergyId = a.EnergyId,
                                EnergyCode = b.EnergyCode,
                                EnergyName = b.EnergyName,
                                SupplierId = a.SupplierId,
                                SupplierCode = c.SupplierCode,
                                SupplierName = c.SupplierName,
                                EnergyPricePropId = a.EnergyPricePropId,
                                Price = a.Price,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.EnergyStage_RecordNotExist");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<EnergyPriceDto> GetEnergyPriceList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.EnergyPrice.AsNoTracking()
                            join b in _DbContext.Energy.AsNoTracking() on a.EnergyId equals b.EnergyId
                            join c in _DbContext.Supplier.AsNoTracking() on a.SupplierId equals c.SupplierId
                            select new EnergyPriceDto
                            {
                                EnergyPriceId = a.EnergyPriceId,
                                EnergyId = a.EnergyId,
                                EnergyCode = b.EnergyCode,
                                EnergyName = b.EnergyName,
                                SupplierId = a.SupplierId,
                                SupplierCode = c.SupplierCode,
                                SupplierName = c.SupplierName,
                                EnergyPricePropId = a.EnergyPricePropId,
                                Price = a.Price,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region EnergyStage

        public QueryResult<EnergyStageDto> GetEnergyStageList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.EnergyStage.AsNoTracking()
                            select new EnergyStageDto
                            {
                                EnergyStageId = a.EnergyStageId,
                                EnergyStageCode = a.EnergyStageCode,
                                EnergyStageName = a.EnergyStageName,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region EnergyConsRecord

        public void CreateEnergyConsRecords(IList<EnergyConsRecordDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    List<EnergyConsRecord> energyConsRecords = new List<EnergyConsRecord>();
                    foreach (var entity in entities)
                    {
                        if (_DbContext.EnergyConsRecord.Any(m => m.EnergyId == entity.EnergyId && m.PhysicalModelType == entity.PhysicalModelType && m.PhysicalModelId == entity.PhysicalModelId && m.StatsDate == entity.StatsDate))
                        {
                            var model = _DbContext.EnergyConsRecord.First(m => m.EnergyId == entity.EnergyId && m.PhysicalModelType == entity.PhysicalModelType && m.PhysicalModelId == entity.PhysicalModelId && m.StatsDate == entity.StatsDate);
                            model.StatsValue = entity.StatsValue;
                            model.DataSource = entity.DataSource;
                            model.DataCategory = entity.DataCategory;
                            model.UnitId = entity.UnitId;
                            model.OpUserId = entity.OpUserId;
                            model.OpDateTime = entity.OpDateTime;
                            model.Memo = entity.Memo;
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            energyConsRecords.Add(new EnergyConsRecord()
                            {
                                EnergyConsRecordId = 0,
                                EnergyId = entity.EnergyId,
                                PhysicalModelType = entity.PhysicalModelType,
                                PhysicalModelId = entity.PhysicalModelId,
                                DataCategory = entity.DataCategory,
                                DataSource = entity.DataSource,
                                Memo = entity.Memo,
                                OpDateTime = entity.OpDateTime,
                                OpUserId = entity.OpUserId,
                                StatsDate = entity.StatsDate,
                                StatsValue = entity.StatsValue,
                                UnitId = entity.UnitId
                            });
                        }
                    }
                    if (energyConsRecords.Count > 0)
                    {
                        _DbContext.EnergyConsRecord.AddRange(energyConsRecords);
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex) { throw; }
        }

        public void CreateEnergyPdConsRecords(List<EnergyPdConsRecordDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    List<EnergyPdConsRecord> energyPdConsRecords = new List<EnergyPdConsRecord>();
                    foreach (var entity in entities)
                    {
                        if (_DbContext.EnergyPdConsRecord.Any(m => m.EnergyId == entity.EnergyId && m.ProductId == entity.ProductId && m.PhysicalModelType == entity.PhysicalModelType && m.PhysicalModelId == entity.PhysicalModelId && m.StatsDate == entity.StatsDate))
                        {
                            var model = _DbContext.EnergyPdConsRecord.First(m => m.EnergyId == entity.EnergyId && m.ProductId == entity.ProductId && m.PhysicalModelType == entity.PhysicalModelType && m.PhysicalModelId == entity.PhysicalModelId && m.StatsDate == entity.StatsDate);
                            model.StatsValue = entity.StatsValue;
                            model.ProdQty = entity.ProdQty;
                            model.DataSource = entity.DataSource;
                            model.DataCategory = entity.DataCategory;
                            model.UnitId = entity.UnitId;
                            model.OpUserId = entity.OpUserId;
                            model.OpDateTime = entity.OpDateTime;
                            model.Memo = entity.Memo;
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            energyPdConsRecords.Add(new EnergyPdConsRecord()
                            {
                                EnergyPdConsRecordId = 0,
                                EnergyId = entity.EnergyId,
                                ProductId = entity.ProductId,
                                ProdQty = entity.ProdQty,
                                PhysicalModelType = entity.PhysicalModelType,
                                PhysicalModelId = entity.PhysicalModelId,
                                DataCategory = entity.DataCategory,
                                DataSource = entity.DataSource,
                                Memo = entity.Memo,
                                OpDateTime = entity.OpDateTime,
                                OpUserId = entity.OpUserId,
                                StatsDate = entity.StatsDate,
                                StatsValue = entity.StatsValue,
                                UnitId = entity.UnitId
                            });
                        }
                    }
                    if (energyPdConsRecords.Count > 0)
                    {
                        _DbContext.EnergyPdConsRecord.AddRange(energyPdConsRecords);
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex) { throw; }
        }

        public QueryResult<EnergyConsRecordDto> GetEnergyConsRecords(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.EnergyConsRecord.Include(m => m.Energy)
                            join b in _DbContext.Unit on a.UnitId equals b.UnitId
                            join c in _DbContext.User on a.OpUserId equals c.UserId
                            select new EnergyConsRecordDto()
                            {
                                EnergyConsRecordId = a.EnergyConsRecordId,
                                UnitId = a.UnitId,
                                DataCategory = a.DataCategory,
                                DataSource = a.DataSource,
                                EnergyId = a.EnergyId,
                                EnergyName = a.Energy.EnergyName,
                                Memo = a.Memo,
                                OpDateTime = a.OpDateTime,
                                OpUserId = a.OpUserId,
                                OpUserName = c.UserName,
                                PhysicalModelId = a.PhysicalModelId,
                                PhysicalModelType = a.PhysicalModelType,
                                StatsDate = a.StatsDate,
                                StatsValue = a.StatsValue,
                                UnitName = b.UnitName,
                                PhysicalModelName = ""
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex) { throw; }
        }

        public QueryResult<EnergyPdConsRecordDto> GetEnergyPdConsRecords(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.EnergyPdConsRecord.Include(m => m.Energy).Include(m => m.Product)
                            join b in _DbContext.Unit on a.UnitId equals b.UnitId
                            join c in _DbContext.User on a.OpUserId equals c.UserId
                            select new EnergyPdConsRecordDto()
                            {
                                EnergyPdConsRecordId = a.EnergyPdConsRecordId,
                                ProductId = a.ProductId,
                                ProductName = a.Product.InventoryName,
                                ProdQty = a.ProdQty,
                                UnitId = a.UnitId,
                                DataCategory = a.DataCategory,
                                DataSource = a.DataSource,
                                EnergyId = a.EnergyId,
                                EnergyName = a.Energy.EnergyName,
                                Memo = a.Memo,
                                OpDateTime = a.OpDateTime,
                                OpUserId = a.OpUserId,
                                OpUserName = c.UserName,
                                PhysicalModelId = a.PhysicalModelId,
                                PhysicalModelType = a.PhysicalModelType,
                                StatsDate = a.StatsDate,
                                StatsValue = a.StatsValue,
                                UnitName = b.UnitName,
                                PhysicalModelName = ""
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex) { throw; }
        }

        #endregion

        #region Meter

        public void CreateMeter(MeterDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //代码重复检查
                    if (_DbContext.Meter.Any(m => m.MeterCode == entity.MeterCode))
                        throw new BusinessException("Service.EnergyStage_DuplicateCode");

                    //先创建DigitalEntity
                    var digitalEntity = new DigitalEntity()
                    {
                        DigitalEntityId = 0,
                        DigitalEntityTypeId = entity.DigitalEntityTypeId,
                        IsEnable = entity.IsEnable,
                    };
                    _DbContext.DigitalEntity.Add(digitalEntity);
                    _DbContext.SaveChanges();

                    //创建Meter
                    var model = new Meter()
                    {
                        MeterId = 0,
                        DigitalEntityId = digitalEntity.DigitalEntityId,
                        EnergyId = entity.EnergyId,
                        MeterCode = entity.MeterCode,
                        MeterName = entity.MeterName,
                        IsManual = entity.IsManual,
                        IsVirtual = entity.IsVirtual,
                        IsEnable = entity.IsEnable,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.Meter.Add(model);
                    _DbContext.SaveChanges();

                    //Meter父级节点
                    if (entity.MeterNode != null && entity.MeterNode.Count > 0)
                    {
                        foreach (var item in entity.MeterNode)
                        {
                            var meterNode = new MeterNode()
                            {
                                Id = 0,
                                CurrentMeterId = model.MeterId,
                                ParentMeterId = item.ParentMeterId,
                            };

                            _DbContext.MeterNode.Add(meterNode);
                            _DbContext.SaveChanges();
                        }
                    }

                    //Meter属于那个供应商
                    if (entity.MeterToSupplier != null && entity.MeterToSupplier.Count > 0)
                    {
                        foreach (var item in entity.MeterToSupplier)
                        {
                            var supplier = new MeterToSupplier()
                            {
                                Id = 0,
                                MeterId = model.MeterId,
                                SupplierId = item.SupplierId,
                            };

                            _DbContext.MeterToSupplier.Add(supplier);
                            _DbContext.SaveChanges();
                        }
                    }

                    //Meter属性跟参数放在DigitalEntity里面
                    if (entity.DigitalEntityParamItem != null && entity.DigitalEntityParamItem.Count > 0)
                    {
                        foreach (var item in entity.DigitalEntityParamItem)
                        {
                            var param = new DigitalEntityParamItem()
                            {
                                DigitalEntityParamItemId = 0,
                                DigitalEntityId = digitalEntity.DigitalEntityId,
                                ParamId = item.ParamId,
                                TagId = item.TagId,
                            };

                            _DbContext.DigitalEntityParamItem.Add(param);
                            _DbContext.SaveChanges();
                        }
                    }

                    //Meter属性跟参数放在DigitalEntity里面
                    if (entity.DigitalEntityPropItem != null && entity.DigitalEntityPropItem.Count > 0)
                    {
                        foreach (var item in entity.DigitalEntityPropItem)
                        {
                            var prop = new DigitalEntityPropItem()
                            {
                                DigitalEntityPropItemId = 0,
                                DigitalEntityId = digitalEntity.DigitalEntityId,
                                PropId = item.PropId,
                                PropValue = item.PropValue,
                            };

                            _DbContext.DigitalEntityPropItem.Add(prop);
                            _DbContext.SaveChanges();
                        }
                    }

                    //能源阶段对应的仪表
                    if (entity.EnergyStageMeter != null && entity.EnergyStageMeter.Count > 0)
                    {
                        foreach (var item in entity.EnergyStageMeter)
                        {
                            var stage = new EnergyStageMeter()
                            {
                                EnergyStageMeterId = 0,
                                MeterId = model.MeterId,
                                EnergyStageId = item.EnergyStageId,
                            };

                            _DbContext.EnergyStageMeter.Add(stage);
                            _DbContext.SaveChanges();
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateMeter(MeterDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //先查找DigitalEntity是否存在
                    var digitalEntity = _DbContext.DigitalEntity
                        .Include(a => a.DigitalEntityParamItem)
                        .Include(a => a.DigitalEntityPropItem)
                        .FirstOrDefault(a => a.DigitalEntityId == entity.DigitalEntityId);

                    //查找Meter是否存在
                    var model = _DbContext.Meter
                        .Include(a => a.EnergyStageMeter)
                        .Include(a => a.MeterNodeCurrentMeter)
                        .Include(a => a.MeterToSupplier)
                        .FirstOrDefault(a => a.MeterId == entity.MeterId);

                    if (model == null || digitalEntity == null)
                        throw new BusinessException("Service.Meter_RecordNotExist");

                    //代码重复检查
                    if (_DbContext.Meter.Any(m => m.MeterCode == entity.MeterCode && m.MeterId != entity.MeterId))
                        throw new BusinessException("Service.EnergyStage_DuplicateCode");

                    //修改DigitalEntity
                    digitalEntity.DigitalEntityTypeId = entity.DigitalEntityTypeId;
                    _DbContext.SaveChanges();

                    //修改Meter
                    model.EnergyId = entity.EnergyId;
                    model.MeterCode = entity.MeterCode;
                    model.MeterName = entity.MeterName;
                    model.IsManual = entity.IsManual;
                    model.IsVirtual = entity.IsVirtual;
                    model.IsEnable = entity.IsEnable;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    //已旧明细为目标取得删除明细
                    foreach (var itemOld in model.EnergyStageMeter)
                    {
                        if (!entity.EnergyStageMeter.Any(w => w.EnergyStageMeterId == itemOld.EnergyStageMeterId))
                        {
                            _DbContext.EnergyStageMeter.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    //已新明细为目标执行新增与更新
                    if (entity.EnergyStageMeter != null && entity.EnergyStageMeter.Count > 0)
                    {
                        foreach (var item in entity.EnergyStageMeter)
                        {
                            var stage = model.EnergyStageMeter.FirstOrDefault(w => w.EnergyStageMeterId == item.EnergyStageMeterId);
                            if (stage == null)
                            {
                                var stageItem = new EnergyStageMeter()
                                {
                                    EnergyStageMeterId = 0,
                                    MeterId = model.MeterId,
                                    EnergyStageId = item.EnergyStageId,
                                };
                                _DbContext.EnergyStageMeter.Add(stageItem);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                stage.EnergyStageId = item.EnergyStageId;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    //已旧明细为目标取得删除明细
                    foreach (var itemOld in model.MeterNodeCurrentMeter)
                    {
                        if (!entity.MeterNode.Any(w => w.Id == itemOld.Id))
                        {
                            _DbContext.MeterNode.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    //已新明细为目标执行新增与更新
                    if (entity.MeterNode != null && entity.MeterNode.Count > 0)
                    {
                        foreach (var item in entity.MeterNode)
                        {
                            var parent = model.MeterNodeCurrentMeter.FirstOrDefault(w => w.Id == item.Id);
                            if (parent == null)
                            {
                                var meterNode = new MeterNode()
                                {
                                    Id = 0,
                                    CurrentMeterId = model.MeterId,
                                    ParentMeterId = item.ParentMeterId,
                                };
                                _DbContext.MeterNode.Add(meterNode);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                parent.ParentMeterId = item.ParentMeterId;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    //已旧明细为目标取得删除明细
                    foreach (var itemOld in model.MeterToSupplier)
                    {
                        if (!entity.MeterToSupplier.Any(w => w.Id == itemOld.Id))
                        {
                            _DbContext.MeterToSupplier.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    //已新明细为目标执行新增与更新
                    if (entity.MeterToSupplier != null && entity.MeterToSupplier.Count > 0)
                    {
                        foreach (var item in entity.MeterToSupplier)
                        {
                            var parent = model.MeterToSupplier.FirstOrDefault(w => w.Id == item.Id);
                            if (parent == null)
                            {
                                var supplier = new MeterToSupplier()
                                {
                                    Id = 0,
                                    MeterId = model.MeterId,
                                    SupplierId = item.SupplierId,
                                };
                                _DbContext.MeterToSupplier.Add(supplier);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                parent.SupplierId = item.SupplierId;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    //已旧明细为目标取得删除明细
                    foreach (var itemOld in digitalEntity.DigitalEntityParamItem)
                    {
                        if (!entity.DigitalEntityParamItem.Any(w => w.DigitalEntityParamItemId == itemOld.DigitalEntityParamItemId))
                        {
                            _DbContext.DigitalEntityParamItem.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    //已新明细为目标执行新增与更新
                    if (entity.DigitalEntityParamItem != null && entity.DigitalEntityParamItem.Count > 0)
                    {
                        foreach (var item in entity.DigitalEntityParamItem)
                        {
                            var param = digitalEntity.DigitalEntityParamItem.FirstOrDefault(w => w.DigitalEntityParamItemId == item.DigitalEntityParamItemId);
                            if (param == null)
                            {
                                var paramItem = new DigitalEntityParamItem()
                                {
                                    DigitalEntityParamItemId = 0,
                                    DigitalEntityId = digitalEntity.DigitalEntityId,
                                    ParamId = item.ParamId,
                                    TagId = item.TagId,
                                };
                                _DbContext.DigitalEntityParamItem.Add(paramItem);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                param.ParamId = item.ParamId;
                                param.TagId = item.TagId;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    //已旧明细为目标取得删除明细
                    foreach (var itemOld in digitalEntity.DigitalEntityPropItem)
                    {
                        if (!entity.DigitalEntityPropItem.Any(w => w.DigitalEntityPropItemId == itemOld.DigitalEntityPropItemId))
                        {
                            _DbContext.DigitalEntityPropItem.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    //已新明细为目标执行新增与更新
                    if (entity.DigitalEntityPropItem != null && entity.DigitalEntityPropItem.Count > 0)
                    {
                        foreach (var item in entity.DigitalEntityPropItem)
                        {
                            var prop = digitalEntity.DigitalEntityPropItem.FirstOrDefault(w => w.DigitalEntityPropItemId == item.DigitalEntityPropItemId);
                            if (prop == null)
                            {
                                var paramItem = new DigitalEntityPropItem()
                                {
                                    DigitalEntityPropItemId = 0,
                                    DigitalEntityId = digitalEntity.DigitalEntityId,
                                    PropId = item.PropId,
                                    PropValue = item.PropValue,
                                };
                                _DbContext.DigitalEntityPropItem.Add(paramItem);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                prop.PropId = item.PropId;
                                prop.PropValue = item.PropValue;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void EnableMeter(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Meter.Find(id);
                    if (model == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    var digitalEntity = _DbContext.DigitalEntity.Find(model.DigitalEntityId);
                    if (digitalEntity == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    model.IsEnable = true;
                    _DbContext.SaveChanges();

                    digitalEntity.IsEnable = true;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DisableMeter(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Meter.Find(id);
                    if (model == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    var digitalEntity = _DbContext.DigitalEntity.Find(model.DigitalEntityId);
                    if (digitalEntity == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    model.IsEnable = false;
                    _DbContext.SaveChanges();

                    digitalEntity.IsEnable = false;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteMeterById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Meter.Find(id);
                    if (model == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    var digitalEntity = _DbContext.DigitalEntity.Find(model.DigitalEntityId);
                    if (digitalEntity == null)
                        throw new BusinessException("Service.EnergyStage_RecordNotExist");

                    if (_DbContext.MeterNode.Any(a => a.ParentMeterId == id))
                        throw new BusinessException("该仪表下存在子仪表，不允许删除");

                    _DbContext.MeterNode.RemoveRange(_DbContext.MeterNode.Where(a => a.CurrentMeterId == model.MeterId));
                    _DbContext.SaveChanges();

                    _DbContext.MeterNode.RemoveRange(_DbContext.MeterNode.Where(a => a.ParentMeterId == model.MeterId));
                    _DbContext.SaveChanges();

                    _DbContext.EnergyStageMeter.RemoveRange(_DbContext.EnergyStageMeter.Where(a => a.MeterId == model.MeterId));
                    _DbContext.SaveChanges();

                    _DbContext.MeterToSupplier.RemoveRange(_DbContext.MeterToSupplier.Where(a => a.MeterId == model.MeterId));
                    _DbContext.SaveChanges();

                    _DbContext.DigitalEntityParamItem.RemoveRange(_DbContext.DigitalEntityParamItem.Where(a => a.DigitalEntityId == digitalEntity.DigitalEntityId));
                    _DbContext.SaveChanges();

                    _DbContext.DigitalEntityPropItem.RemoveRange(_DbContext.DigitalEntityPropItem.Where(a => a.DigitalEntityId == digitalEntity.DigitalEntityId));
                    _DbContext.SaveChanges();

                    _DbContext.Meter.Remove(model);
                    _DbContext.SaveChanges();

                    _DbContext.DigitalEntity.Remove(digitalEntity);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public MeterDto GetMeterById(int id)
        {
            try
            {
                var query = from a in _DbContext.Meter.AsNoTracking()
                            join b in _DbContext.Energy.AsNoTracking() on a.EnergyId equals b.EnergyId
                            join d in _DbContext.DigitalEntity.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                            join e in _DbContext.DigitalEntityType.AsNoTracking() on d.DigitalEntityTypeId equals e.DigitalEntityTypeId
                            join g in _DbContext.MeterToSupplier.AsNoTracking() on a.MeterId equals g.MeterId into gTemp
                            from gs in gTemp.DefaultIfEmpty()
                            join h in _DbContext.Supplier.AsNoTracking() on gs.SupplierId equals h.SupplierId into hTemp
                            from hs in hTemp.DefaultIfEmpty()
                            where a.MeterId == id
                            select new MeterDto
                            {
                                MeterId = a.MeterId,
                                EnergyId = a.EnergyId,
                                EnergyCode = b.EnergyCode,
                                EnergyName = b.EnergyName,
                                SupplierId = gs.SupplierId,
                                SupplierCode = hs.SupplierCode,
                                SupplierName = hs.SupplierName,
                                DigitalEntityTypeId = d.DigitalEntityTypeId,
                                DigitalEntityTypeCode = e.DigitalEntityTypeCode,
                                DigitalEntityTypeName = e.DigitalEntityTypeName,
                                DigitalEntityTypeIcon = e.DigitalEntityTypeIcon,
                                DigitalEntityId = a.DigitalEntityId,
                                MeterCode = a.MeterCode,
                                MeterName = a.MeterName,
                                IsManual = a.IsManual,
                                IsVirtual = a.IsVirtual,
                                IsEnable = a.IsEnable,
                                Memo = a.Memo,
                                DigitalEntityParamItem = (from aa in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                                          join ab in _DbContext.Param.AsNoTracking() on aa.ParamId equals ab.ParamId
                                                          join ac in _DbContext.Tag.AsNoTracking() on aa.TagId equals ac.TagId
                                                          join ad in _DbContext.Device.AsNoTracking() on ac.DeviceId equals ad.DeviceId
                                                          join ae in _DbContext.Channel.AsNoTracking() on ad.ChannelId equals ae.ChannelId
                                                          join af in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on aa.ParamId equals af.ParamId
                                                          where aa.DigitalEntityId == a.DigitalEntityId
                                                          select new DigitalEntityParamItemDto
                                                          {
                                                              DigitalEntityParamItemId = aa.DigitalEntityParamItemId,
                                                              DigitalEntityId = aa.DigitalEntityId,
                                                              ParamId = aa.ParamId,
                                                              ParamCode = ab.ParamCode,
                                                              ParamName = ab.ParamName,
                                                              TagId = aa.TagId,
                                                              TagName = ac.TagName,
                                                              TagFullName = ae.ChannelName + "." + ad.DeviceName + "." + ac.TagName,
                                                          }).ToList(),
                                DigitalEntityPropItem = (from ba in _DbContext.DigitalEntityPropItem.AsNoTracking()
                                                         join bb in _DbContext.Prop.AsNoTracking() on ba.PropId equals bb.PropId
                                                         where ba.DigitalEntityId == a.DigitalEntityId
                                                         select new DigitalEntityPropItemDto
                                                         {
                                                             DigitalEntityPropItemId = ba.DigitalEntityPropItemId,
                                                             DigitalEntityId = ba.DigitalEntityId,
                                                             PropId = ba.PropId,
                                                             PropCode = bb.PropCode,
                                                             PropName = bb.PropName,
                                                             PropValue = ba.PropValue,
                                                         }).ToList(),
                                MeterNode = (from ca in _DbContext.MeterNode.AsNoTracking()
                                             where ca.CurrentMeterId == a.MeterId
                                             select new MeterNodeDto
                                             {
                                                 Id = ca.Id,
                                                 CurrentMeterId = ca.CurrentMeterId,
                                                 ParentMeterId = ca.ParentMeterId,
                                             }).ToList(),
                                EnergyStageMeter = (from ea in _DbContext.EnergyStageMeter.AsNoTracking()
                                                    join eb in _DbContext.EnergyStage.AsNoTracking() on ea.EnergyStageId equals eb.EnergyStageId
                                                    where ea.MeterId == a.MeterId
                                                    select new EnergyStageMeterDto
                                                    {
                                                        EnergyStageMeterId = ea.EnergyStageMeterId,
                                                        MeterId = ea.MeterId,
                                                        EnergyStageId = ea.EnergyStageId,
                                                        EnergyStageCode = eb.EnergyStageCode,
                                                        EnergyStageName = eb.EnergyStageName,
                                                    }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.EnergyStage_RecordNotExist");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<MeterDto> GetMeterList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Meter.AsNoTracking()
                            join b in _DbContext.Energy.AsNoTracking() on a.EnergyId equals b.EnergyId
                            join d in _DbContext.DigitalEntity.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                            join e in _DbContext.DigitalEntityType.AsNoTracking() on d.DigitalEntityTypeId equals e.DigitalEntityTypeId
                            join g in _DbContext.MeterToSupplier.AsNoTracking() on a.MeterId equals g.MeterId into gTemp
                            from gs in gTemp.DefaultIfEmpty()
                            join h in _DbContext.Supplier.AsNoTracking() on gs.SupplierId equals h.SupplierId into hTemp
                            from hs in hTemp.DefaultIfEmpty()
                            select new MeterDto
                            {
                                MeterId = a.MeterId,
                                EnergyId = a.EnergyId,
                                EnergyCode = b.EnergyCode,
                                EnergyName = b.EnergyName,
                                SupplierId = gs.SupplierId,
                                SupplierCode = hs.SupplierCode,
                                SupplierName = hs.SupplierName,
                                DigitalEntityTypeId = d.DigitalEntityTypeId,
                                DigitalEntityTypeCode = e.DigitalEntityTypeCode,
                                DigitalEntityTypeName = e.DigitalEntityTypeName,
                                DigitalEntityTypeIcon = e.DigitalEntityTypeIcon,
                                DigitalEntityId = a.DigitalEntityId,
                                MeterCode = a.MeterCode,
                                MeterName = a.MeterName,
                                IsManual = a.IsManual,
                                IsVirtual = a.IsVirtual,
                                IsEnable = a.IsEnable,
                                Memo = a.Memo,
                                DigitalEntityParamItem = (from aa in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                                          join ab in _DbContext.Param.AsNoTracking() on aa.ParamId equals ab.ParamId
                                                          join ac in _DbContext.Tag.AsNoTracking() on aa.TagId equals ac.TagId
                                                          join ad in _DbContext.Device.AsNoTracking() on ac.DeviceId equals ad.DeviceId
                                                          join ae in _DbContext.Channel.AsNoTracking() on ad.ChannelId equals ae.ChannelId
                                                          join af in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on aa.ParamId equals af.ParamId
                                                          where aa.DigitalEntityId == a.DigitalEntityId
                                                          select new DigitalEntityParamItemDto
                                                          {
                                                              DigitalEntityParamItemId = aa.DigitalEntityParamItemId,
                                                              DigitalEntityId = aa.DigitalEntityId,
                                                              ParamId = aa.ParamId,
                                                              ParamCode = ab.ParamCode,
                                                              ParamName = ab.ParamName,
                                                              TagId = aa.TagId,
                                                              TagName = ac.TagName,
                                                              TagFullName = ae.ChannelName + "." + ad.DeviceName + "." + ac.TagName,
                                                          }).ToList(),
                                DigitalEntityPropItem = (from ba in _DbContext.DigitalEntityPropItem.AsNoTracking()
                                                         join bb in _DbContext.Prop.AsNoTracking() on ba.PropId equals bb.PropId
                                                         where ba.DigitalEntityId == a.DigitalEntityId
                                                         select new DigitalEntityPropItemDto
                                                         {
                                                             DigitalEntityPropItemId = ba.DigitalEntityPropItemId,
                                                             DigitalEntityId = ba.DigitalEntityId,
                                                             PropId = ba.PropId,
                                                             PropCode = bb.PropCode,
                                                             PropName = bb.PropName,
                                                             PropValue = ba.PropValue,
                                                         }).ToList(),
                                MeterNode = (from ca in _DbContext.MeterNode.AsNoTracking()
                                             where ca.CurrentMeterId == a.MeterId
                                             select new MeterNodeDto
                                             {
                                                 Id = ca.Id,
                                                 CurrentMeterId = ca.CurrentMeterId,
                                                 ParentMeterId = ca.ParentMeterId,
                                             }).ToList(),
                                EnergyStageMeter = (from ea in _DbContext.EnergyStageMeter.AsNoTracking()
                                                    join eb in _DbContext.EnergyStage.AsNoTracking() on ea.EnergyStageId equals eb.EnergyStageId
                                                    where ea.MeterId == a.MeterId
                                                    select new EnergyStageMeterDto
                                                    {
                                                        EnergyStageMeterId = ea.EnergyStageMeterId,
                                                        MeterId = ea.MeterId,
                                                        EnergyStageId = ea.EnergyStageId,
                                                        EnergyStageCode = eb.EnergyStageCode,
                                                        EnergyStageName = eb.EnergyStageName,
                                                    }).ToList(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region 能源报表

        ///// <summary>
        ///// 区域能耗分析
        ///// </summary>
        ///// <param name="areaId"></param>
        ///// <param name="startTime"></param>
        ///// <param name="endTime"></param>
        ///// <returns></returns>
        //public EnergyConsumptionAnalysisDto AreaEnergyConsumption(int areaId, DateTime startTime, DateTime endTime)
        //{
        //    try
        //    {
        //        //查询所有的班次信息
        //        var workShifts = _DbContext.WorkShift.ToList();

        //        //根据车间获取该车间的所有仪表
        //        var meters = (from a in _DbContext.Meter
        //                      join c in _DbContext.Energy on a.EnergyId equals c.EnergyId
        //                      join d in _DbContext.Unit on c.EnergyUnitId equals d.UnitId
        //                      join e in _DbContext.Unit on c.ThermalUnitId equals e.UnitId
        //                      join f in _DbContext.Unit on c.Co2eqUnitId equals f.UnitId
        //                      where a.PhysicalModelType == 1001 && a.PhysicalModelId == areaId && a.IsEnable == true
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          a.EnergyId,
        //                          c.EnergyCode,
        //                          c.EnergyName,
        //                          c.EnergyImage,
        //                          c.EnergyUnitId,
        //                          d.UnitCode,
        //                          d.UnitName,
        //                          c.ThermalUnitId,
        //                          ThermalUnitCode = e.UnitCode,
        //                          ThermalUnitName = e.UnitName,
        //                          c.ThermalExchangeRate,
        //                          c.Co2eqUnitId,
        //                          Co2eqUnitCode = f.UnitCode,
        //                          Co2eqUnitName = f.UnitName,
        //                          c.Co2eqExchageRate,
        //                      }).ToList();

        //        if (meters == null || meters.Count <= 0)
        //        {
        //            return null;
        //        }

        //        //从能源耗用每日汇总表里面获取这些仪表的耗用数据
        //        var meterIds = meters.Select(a => a.MeterId).Distinct().ToList();
        //        var result = (from a in _DbContext.MeterEnergyConsHhrAgg
        //                      where meterIds.Contains(a.MeterId) && a.StatsDate >= DateOnly.FromDateTime(startTime) && a.StatsDate < DateOnly.FromDateTime(endTime.AddDays(2))
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          SummaryDate = a.StatsDate.ToDateTime(TimeOnly.MinValue),
        //                          ConsVolume = a.StatsValue,
        //                      }).ToList();

        //        //根据仪表对应的能源介质，分开进行统计
        //        //1.获取能源介质种类
        //        var energyIds = meters.Select(a => a.EnergyId).Distinct().ToList();
        //        //2.根据能源介质的不同获取相应的仪表
        //        List<EnergyConsumptionDto> energyConsumptions = new List<EnergyConsumptionDto>();

        //        if (workShifts != null && workShifts.Count > 0)
        //        {
        //            foreach (var energyId in energyIds)
        //            {
        //                //1.获取该能源对应的仪表
        //                var currentMeters = meters.Where(a => a.EnergyId == energyId).ToList();
        //                var currentMeterIds = currentMeters.Select(a => a.MeterId).Distinct().ToList();

        //                decimal comsumption = 0m;
        //                for (DateTime current = startTime; current < endTime; current = current.AddDays(1))
        //                {
        //                    DateTime start = current;
        //                    DateTime end = current.AddDays(1);

        //                    //拼接班次的时间
        //                    foreach (var workShift in workShifts)
        //                    {
        //                        if (workShift.IsCrossDay == 1)
        //                        {
        //                            start = current.Date + workShift.StartTime.ToTimeSpan();
        //                            end = current.AddDays(1).Date + workShift.EndTime.ToTimeSpan();
        //                        }
        //                        else
        //                        {
        //                            start = current.Date + workShift.StartTime.ToTimeSpan();
        //                            end = current.Date + workShift.EndTime.ToTimeSpan();
        //                        }

        //                        comsumption += result.Where(x => currentMeterIds.Contains(x.MeterId) && x.SummaryDate >= start && x.SummaryDate < end).Sum(a => a.ConsVolume);
        //                    }
        //                }

        //                //3.汇总计算结果
        //                var energyConsumption = new EnergyConsumptionDto();
        //                energyConsumption.EnergyId = currentMeters[0].EnergyId;
        //                energyConsumption.EnergyCode = currentMeters[0].EnergyCode;
        //                energyConsumption.EnergyName = currentMeters[0].EnergyName;
        //                energyConsumption.EnergyImage = currentMeters[0].EnergyImage;
        //                energyConsumption.UnitId = currentMeters[0].EnergyUnitId;
        //                energyConsumption.UnitCode = currentMeters[0].UnitCode;
        //                energyConsumption.UnitName = currentMeters[0].UnitName;
        //                energyConsumption.Comsumption = comsumption;
        //                energyConsumption.ThermalExchangeRate = currentMeters[0].ThermalExchangeRate;
        //                energyConsumption.ThermalComsumption = comsumption * currentMeters[0].ThermalExchangeRate;
        //                energyConsumption.ThermalUnitId = currentMeters[0].ThermalUnitId;
        //                energyConsumption.ThermalUnitCode = currentMeters[0].ThermalUnitCode;
        //                energyConsumption.ThermalUnitName = currentMeters[0].ThermalUnitName;
        //                energyConsumption.Co2eqExchageRate = currentMeters[0].Co2eqExchageRate;
        //                energyConsumption.Co2eqComsumption = comsumption * currentMeters[0].Co2eqExchageRate;
        //                energyConsumption.Co2eqUnitId = currentMeters[0].Co2eqUnitId;
        //                energyConsumption.Co2eqUnitCode = currentMeters[0].Co2eqUnitCode;
        //                energyConsumption.Co2eqUnitName = currentMeters[0].Co2eqUnitName;

        //                energyConsumptions.Add(energyConsumption);
        //            }
        //        }
        //        else
        //        {
        //            foreach (var energyId in energyIds)
        //            {
        //                //1.获取该能源对应的仪表
        //                var currentMeters = meters.Where(a => a.EnergyId == energyId).ToList();
        //                var currentMeterIds = currentMeters.Select(a => a.MeterId).Distinct().ToList();
        //                var datas = result.Where(a => currentMeterIds.Contains(a.MeterId) && a.SummaryDate >= startTime && a.SummaryDate < endTime).ToList();
        //                //2.计算仪表的总能耗
        //                decimal totalDiffValue = datas.Sum(a => a.ConsVolume);

        //                //3.汇总计算结果
        //                var energyConsumption = new EnergyConsumptionDto();
        //                energyConsumption.EnergyId = currentMeters[0].EnergyId;
        //                energyConsumption.EnergyCode = currentMeters[0].EnergyCode;
        //                energyConsumption.EnergyName = currentMeters[0].EnergyName;
        //                energyConsumption.EnergyImage = currentMeters[0].EnergyImage;
        //                energyConsumption.UnitId = currentMeters[0].EnergyUnitId;
        //                energyConsumption.UnitCode = currentMeters[0].UnitCode;
        //                energyConsumption.UnitName = currentMeters[0].UnitName;
        //                energyConsumption.Comsumption = totalDiffValue;
        //                energyConsumption.ThermalExchangeRate = currentMeters[0].ThermalExchangeRate;
        //                energyConsumption.ThermalComsumption = totalDiffValue * currentMeters[0].ThermalExchangeRate;
        //                energyConsumption.ThermalUnitId = currentMeters[0].ThermalUnitId;
        //                energyConsumption.ThermalUnitCode = currentMeters[0].ThermalUnitCode;
        //                energyConsumption.ThermalUnitName = currentMeters[0].ThermalUnitName;
        //                energyConsumption.Co2eqExchageRate = currentMeters[0].Co2eqExchageRate;
        //                energyConsumption.Co2eqComsumption = totalDiffValue * currentMeters[0].Co2eqExchageRate;
        //                energyConsumption.Co2eqUnitId = currentMeters[0].Co2eqUnitId;
        //                energyConsumption.Co2eqUnitCode = currentMeters[0].Co2eqUnitCode;
        //                energyConsumption.Co2eqUnitName = currentMeters[0].Co2eqUnitName;

        //                energyConsumptions.Add(energyConsumption);
        //            }
        //        }

        //        //拼接数据结构
        //        var energyConsumptionAnalysis = new EnergyConsumptionAnalysisDto();
        //        energyConsumptionAnalysis.ComprehensiveThermalEnergyConsumption = energyConsumptions.Sum(a => a.ThermalComsumption);
        //        energyConsumptionAnalysis.ComprehensiveCo2eqEnergyConsumption = energyConsumptions.Sum(a => a.Co2eqComsumption);
        //        energyConsumptionAnalysis.EnergyConsumption = energyConsumptions;

        //        return energyConsumptionAnalysis;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        ///// <summary>
        ///// 区域能耗分析，日视图，明细精确到天
        ///// </summary>
        ///// <param name="areaId"></param>
        ///// <param name="energyId"></param>
        ///// <param name="startTime"></param>
        ///// <param name="endTime"></param>
        ///// <returns></returns>
        //public List<DailyEnergyConsumptionDto> DailyAreaEnergyConsumption(int areaId, int energyId, DateTime startTime, DateTime endTime)
        //{
        //    try
        //    {
        //        var dailyEnergyConsumptions = new List<DailyEnergyConsumptionDto>();

        //        //查询所有的班次信息
        //        var workShifts = _DbContext.WorkShift.ToList();

        //        //根据areaId是否为0，判断是查所有区域还是特定的区域
        //        var areas = _DbContext.Area.ToList();
        //        if (areaId > 0)
        //        {
        //            areas = areas.Where(a => a.AreaId == areaId).ToList();
        //        }

        //        var areaIDs = areas.Select(a => a.AreaId).ToList();

        //        //获取该区域的所有仪表
        //        var meters = (from a in _DbContext.MeterPhysicalRel
        //                      join b in _DbContext.Meter on a.MeterId equals b.MeterId
        //                      join c in _DbContext.Energy on b.EnergyId equals c.EnergyId
        //                      join d in _DbContext.Unit on c.EnergyUnitId equals d.UnitId
        //                      join e in _DbContext.Unit on c.ThermalUnitId equals e.UnitId
        //                      join f in _DbContext.Unit on c.Co2eqUnitId equals f.UnitId
        //                      where a.PhysicalModelType == 1001 && areaIDs.Contains(a.PhysicalModelId) && b.EnergyId == energyId && b.IsEnable == true
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          b.EnergyId,
        //                          c.EnergyCode,
        //                          c.EnergyName,
        //                          c.EnergyImage,
        //                          c.EnergyUnitId,
        //                          d.UnitCode,
        //                          d.UnitName,
        //                          c.ThermalUnitId,
        //                          ThermalUnitCode = e.UnitCode,
        //                          ThermalUnitName = e.UnitName,
        //                          c.ThermalExchangeRate,
        //                          c.Co2eqUnitId,
        //                          Co2eqUnitCode = f.UnitCode,
        //                          Co2eqUnitName = f.UnitName,
        //                          c.Co2eqExchageRate,
        //                      }).ToList();

        //        if (meters == null || meters.Count <= 0)
        //        {
        //            return null;
        //        }

        //        //从能源耗用每日汇总表里面获取这些仪表的耗用数据
        //        var meterIds = meters.Select(a => a.MeterId).Distinct().ToList();
        //        var result = (from a in _DbContext.MeterEnergyConsHhrAgg
        //                      where meterIds.Contains(a.MeterId) && a.StatsDate >= DateOnly.FromDateTime(startTime) && a.StatsDate < DateOnly.FromDateTime(endTime.AddDays(2))
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          SummaryDate = a.StatsDate.ToDateTime(TimeOnly.MinValue),
        //                          ConsVolume = a.StatsValue,
        //                      }).ToList();

        //        //根据天的维度去统计
        //        for (DateTime current = startTime; current < endTime; current = current.AddDays(1))
        //        {
        //            DateTime start = current;
        //            DateTime end = current.AddDays(1);

        //            if (workShifts != null && workShifts.Count > 0)
        //            {
        //                decimal comsumption = 0m;

        //                //拼接班次的时间
        //                foreach (var workShift in workShifts)
        //                {
        //                    if (workShift.IsCrossDay == 1)
        //                    {
        //                        start = current.Date + workShift.StartTime.ToTimeSpan();
        //                        end = current.AddDays(1).Date + workShift.EndTime.ToTimeSpan();
        //                    }
        //                    else
        //                    {
        //                        start = current.Date + workShift.StartTime.ToTimeSpan();
        //                        end = current.Date + workShift.EndTime.ToTimeSpan();
        //                    }

        //                    comsumption += result.Where(x => x.SummaryDate >= start && x.SummaryDate < end).Sum(a => a.ConsVolume);
        //                }

        //                var dailyEnergyConsumption = new DailyEnergyConsumptionDto();
        //                dailyEnergyConsumption.Day = current.Date.ToString();
        //                dailyEnergyConsumption.Comsumption = comsumption;

        //                dailyEnergyConsumptions.Add(dailyEnergyConsumption);
        //            }
        //            else
        //            {
        //                var datas = result.Where(a => a.SummaryDate >= start && a.SummaryDate < end).ToList();
        //                decimal totalDiffValue = datas.Sum(a => a.ConsVolume);

        //                var dailyEnergyConsumption = new DailyEnergyConsumptionDto();
        //                dailyEnergyConsumption.Day = current.Date.ToString();
        //                dailyEnergyConsumption.Comsumption = totalDiffValue;

        //                dailyEnergyConsumptions.Add(dailyEnergyConsumption);
        //            }
        //        }

        //        return dailyEnergyConsumptions;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        ///// <summary>
        ///// 车间能耗分析，日视图，明细精确到天
        ///// </summary>
        ///// <param name="workCenterId"></param>
        ///// <param name="energyId"></param>
        ///// <param name="startTime"></param>
        ///// <param name="endTime"></param>
        ///// <returns></returns>
        //public List<DailyEnergyConsumptionDto> DailyWorkCenterEnergyConsumption(int workCenterId, int energyId, DateTime startTime, DateTime endTime)
        //{
        //    try
        //    {
        //        var dailyEnergyConsumptions = new List<DailyEnergyConsumptionDto>();

        //        //查询所有的班次信息
        //        var workShifts = _DbContext.WorkShift.ToList();

        //        //根据workCenterId是否为0，判断是查所有车间还是特定的车间
        //        var workCenters = _DbContext.WorkCenter.ToList();
        //        if (workCenterId > 0)
        //        {
        //            workCenters = workCenters.Where(a => a.WorkCenterId == workCenterId).ToList();
        //        }

        //        var workCenterIDs = workCenters.Select(a => a.WorkCenterId).ToList();

        //        //获取该车间的所有仪表
        //        var meters = (from a in _DbContext.MeterPhysicalRel
        //                      join b in _DbContext.Meter on a.MeterId equals b.MeterId
        //                      join c in _DbContext.Energy on b.EnergyId equals c.EnergyId
        //                      join d in _DbContext.Unit on c.EnergyUnitId equals d.UnitId
        //                      join e in _DbContext.Unit on c.ThermalUnitId equals e.UnitId
        //                      join f in _DbContext.Unit on c.Co2eqUnitId equals f.UnitId
        //                      where a.PhysicalModelType == 1002 && workCenterIDs.Contains(a.PhysicalModelId) && b.EnergyId == energyId && b.IsEnable == true
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          b.EnergyId,
        //                          c.EnergyCode,
        //                          c.EnergyName,
        //                          c.EnergyImage,
        //                          c.EnergyUnitId,
        //                          d.UnitCode,
        //                          d.UnitName,
        //                          c.ThermalUnitId,
        //                          ThermalUnitCode = e.UnitCode,
        //                          ThermalUnitName = e.UnitName,
        //                          c.ThermalExchangeRate,
        //                          c.Co2eqUnitId,
        //                          Co2eqUnitCode = f.UnitCode,
        //                          Co2eqUnitName = f.UnitName,
        //                          c.Co2eqExchageRate,
        //                      }).ToList();

        //        if (meters == null || meters.Count <= 0)
        //        {
        //            return null;
        //        }

        //        //从能源耗用每日汇总表里面获取这些仪表的耗用数据
        //        var meterIds = meters.Select(a => a.MeterId).Distinct().ToList();
        //        var result = (from a in _DbContext.MeterEnergyConsHhrAgg
        //                      where meterIds.Contains(a.MeterId) && a.StatsDate >= DateOnly.FromDateTime(startTime) && a.StatsDate < DateOnly.FromDateTime(endTime.AddDays(2))
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          SummaryDate = a.StatsDate.ToDateTime(TimeOnly.MinValue),
        //                          ConsVolume = a.StatsValue,
        //                      }).ToList();

        //        //根据天的维度去统计
        //        for (DateTime current = startTime; current < endTime; current = current.AddDays(1))
        //        {
        //            DateTime start = current;
        //            DateTime end = current.AddDays(1);

        //            if (workShifts != null && workShifts.Count > 0)
        //            {
        //                decimal comsumption = 0m;

        //                //拼接班次的时间
        //                foreach (var workShift in workShifts)
        //                {
        //                    if (workShift.IsCrossDay == 1)
        //                    {
        //                        start = current.Date + workShift.StartTime.ToTimeSpan();
        //                        end = current.AddDays(1).Date + workShift.EndTime.ToTimeSpan();
        //                    }
        //                    else
        //                    {
        //                        start = current.Date + workShift.StartTime.ToTimeSpan();
        //                        end = current.Date + workShift.EndTime.ToTimeSpan();
        //                    }

        //                    comsumption += result.Where(x => x.SummaryDate >= start && x.SummaryDate < end).Sum(a => a.ConsVolume);
        //                }

        //                var dailyEnergyConsumption = new DailyEnergyConsumptionDto();
        //                dailyEnergyConsumption.Day = current.Date.ToString();
        //                dailyEnergyConsumption.Comsumption = comsumption;

        //                dailyEnergyConsumptions.Add(dailyEnergyConsumption);
        //            }
        //            else
        //            {
        //                var datas = result.Where(a => a.SummaryDate >= start && a.SummaryDate < end).ToList();
        //                decimal totalDiffValue = datas.Sum(a => a.ConsVolume);

        //                var dailyEnergyConsumption = new DailyEnergyConsumptionDto();
        //                dailyEnergyConsumption.Day = current.Date.ToString();
        //                dailyEnergyConsumption.Comsumption = totalDiffValue;

        //                dailyEnergyConsumptions.Add(dailyEnergyConsumption);
        //            }
        //        }

        //        return dailyEnergyConsumptions;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        ///// <summary>
        ///// 机台能耗分析，日视图，明细精确到天
        ///// </summary>
        ///// <param name="workUnitId"></param>
        ///// <param name="energyId"></param>
        ///// <param name="startTime"></param>
        ///// <param name="endTime"></param>
        ///// <returns></returns>
        //public List<DailyEnergyConsumptionDto> DailyWorkUnitEnergyConsumption(int workUnitId, int energyId, DateTime startTime, DateTime endTime)
        //{
        //    try
        //    {
        //        var dailyEnergyConsumptions = new List<DailyEnergyConsumptionDto>();

        //        //查询所有的班次信息
        //        var workShifts = _DbContext.WorkShift.ToList();

        //        //根据workCenterId是否为0，判断是查所有机台还是特定的机台
        //        var workUnits = _DbContext.WorkUnit.ToList();
        //        if (workUnitId > 0)
        //        {
        //            workUnits = workUnits.Where(a => a.WorkUnitId == workUnitId).ToList();
        //        }

        //        var workUnitIDs = workUnits.Select(a => a.WorkUnitId).ToList();

        //        //获取该机台的所有仪表
        //        var meters = (from a in _DbContext.MeterPhysicalRel
        //                      join b in _DbContext.Meter on a.MeterId equals b.MeterId
        //                      join c in _DbContext.Energy on b.EnergyId equals c.EnergyId
        //                      join d in _DbContext.Unit on c.EnergyUnitId equals d.UnitId
        //                      join e in _DbContext.Unit on c.ThermalUnitId equals e.UnitId
        //                      join f in _DbContext.Unit on c.Co2eqUnitId equals f.UnitId
        //                      where a.PhysicalModelType == 1003 && workUnitIDs.Contains(a.PhysicalModelId) && b.EnergyId == energyId && b.IsEnable == true
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          b.EnergyId,
        //                          c.EnergyCode,
        //                          c.EnergyName,
        //                          c.EnergyImage,
        //                          c.EnergyUnitId,
        //                          d.UnitCode,
        //                          d.UnitName,
        //                          c.ThermalUnitId,
        //                          ThermalUnitCode = e.UnitCode,
        //                          ThermalUnitName = e.UnitName,
        //                          c.ThermalExchangeRate,
        //                          c.Co2eqUnitId,
        //                          Co2eqUnitCode = f.UnitCode,
        //                          Co2eqUnitName = f.UnitName,
        //                          c.Co2eqExchageRate,
        //                      }).ToList();

        //        if (meters == null || meters.Count <= 0)
        //        {
        //            return null;
        //        }

        //        //从能源耗用每日汇总表里面获取这些仪表的耗用数据
        //        var meterIds = meters.Select(a => a.MeterId).Distinct().ToList();
        //        var result = (from a in _DbContext.MeterEnergyConsHhrAgg
        //                      where meterIds.Contains(a.MeterId) && a.StatsDate >= DateOnly.FromDateTime(startTime) && a.StatsDate < DateOnly.FromDateTime(endTime.AddDays(2))
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          SummaryDate = a.StatsDate.ToDateTime(TimeOnly.MinValue),
        //                          ConsVolume = a.StatsValue,
        //                      }).ToList();

        //        //根据天的维度去统计
        //        for (DateTime current = startTime; current < endTime; current = current.AddDays(1))
        //        {
        //            DateTime start = current;
        //            DateTime end = current.AddDays(1);

        //            if (workShifts != null && workShifts.Count > 0)
        //            {
        //                decimal comsumption = 0m;

        //                //拼接班次的时间
        //                foreach (var workShift in workShifts)
        //                {
        //                    if (workShift.IsCrossDay == 1)
        //                    {
        //                        start = current.Date + workShift.StartTime.ToTimeSpan();
        //                        end = current.AddDays(1).Date + workShift.EndTime.ToTimeSpan();
        //                    }
        //                    else
        //                    {
        //                        start = current.Date + workShift.StartTime.ToTimeSpan();
        //                        end = current.Date + workShift.EndTime.ToTimeSpan();
        //                    }

        //                    comsumption += result.Where(x => x.SummaryDate >= start && x.SummaryDate < end).Sum(a => a.ConsVolume);
        //                }

        //                var dailyEnergyConsumption = new DailyEnergyConsumptionDto();
        //                dailyEnergyConsumption.Day = current.Date.ToString();
        //                dailyEnergyConsumption.Comsumption = comsumption;

        //                dailyEnergyConsumptions.Add(dailyEnergyConsumption);
        //            }
        //            else
        //            {
        //                var datas = result.Where(a => a.SummaryDate >= start && a.SummaryDate < end).ToList();
        //                decimal totalDiffValue = datas.Sum(a => a.ConsVolume);

        //                var dailyEnergyConsumption = new DailyEnergyConsumptionDto();
        //                dailyEnergyConsumption.Day = current.Date.ToString();
        //                dailyEnergyConsumption.Comsumption = totalDiffValue;

        //                dailyEnergyConsumptions.Add(dailyEnergyConsumption);
        //            }
        //        }

        //        return dailyEnergyConsumptions;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        //public List<DailyEnergyConsumptionAnalysisDto> DailyWorkUnitEnergyConsumptionAnalysis(int workUnitId, DateTime startTime, DateTime endTime)
        //{
        //    try
        //    {
        //        List<DailyEnergyConsumptionAnalysisDto> dailyEnergyConsumptionAnalyses = new List<DailyEnergyConsumptionAnalysisDto>();

        //        //查询所有的班次信息
        //        var workShifts = _DbContext.WorkShift.ToList();

        //        //根据areaId是否为0，判断是查所有区域还是特定的区域
        //        var workUnits = _DbContext.WorkUnit.ToList();
        //        if (workUnitId > 0)
        //        {
        //            workUnits = workUnits.Where(a => a.WorkUnitId == workUnitId).ToList();
        //        }

        //        var workUnitIDs = workUnits.Select(a => a.WorkUnitId).ToList();

        //        //获取该区域的所有仪表
        //        var meters = (from a in _DbContext.MeterPhysicalRel
        //                      join b in _DbContext.Meter on a.MeterId equals b.MeterId
        //                      join c in _DbContext.Energy on b.EnergyId equals c.EnergyId
        //                      join d in _DbContext.Unit on c.EnergyUnitId equals d.UnitId
        //                      join e in _DbContext.Unit on c.ThermalUnitId equals e.UnitId
        //                      join f in _DbContext.Unit on c.Co2eqUnitId equals f.UnitId
        //                      where a.PhysicalModelType == 1003 && workUnitIDs.Contains(a.PhysicalModelId) && b.IsEnable == true
        //                      select new
        //                      {
        //                          a.PhysicalModelId,
        //                          a.MeterId,
        //                          b.EnergyId,
        //                          c.EnergyCode,
        //                          c.EnergyName,
        //                          c.EnergyImage,
        //                          c.EnergyUnitId,
        //                          d.UnitCode,
        //                          d.UnitName,
        //                          c.ThermalUnitId,
        //                          ThermalUnitCode = e.UnitCode,
        //                          ThermalUnitName = e.UnitName,
        //                          c.ThermalExchangeRate,
        //                          c.Co2eqUnitId,
        //                          Co2eqUnitCode = f.UnitCode,
        //                          Co2eqUnitName = f.UnitName,
        //                          c.Co2eqExchageRate,
        //                      }).ToList();

        //        if (meters == null || meters.Count <= 0)
        //        {
        //            return null;
        //        }

        //        //从能源耗用每日汇总表里面获取这些仪表的耗用数据
        //        var meterIds = meters.Select(a => a.MeterId).Distinct().ToList();
        //        var result = (from a in _DbContext.MeterEnergyConsHhrAgg
        //                      where meterIds.Contains(a.MeterId) && a.StatsDate >= DateOnly.FromDateTime(startTime) && a.StatsDate < DateOnly.FromDateTime(endTime.AddDays(2))
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          SummaryDate = a.StatsDate.ToDateTime(TimeOnly.MinValue),
        //                          ConsVolume = a.StatsValue,
        //                      }).ToList();

        //        //获取能源介质种类
        //        var energyIds = meters.Select(a => a.EnergyId).Distinct().ToList();

        //        //根据天的维度去统计
        //        for (DateTime current = startTime; current < endTime; current = current.AddDays(1))
        //        {
        //            DateTime start = current;
        //            DateTime end = current.AddDays(1);

        //            var dailyEnergyConsumptionAnalysis = new DailyEnergyConsumptionAnalysisDto();
        //            List<WorkUnitEnergyConsumptionDto> workUnitEnergyConsumptions = new List<WorkUnitEnergyConsumptionDto>();

        //            if (workShifts != null && workShifts.Count > 0)
        //            {
        //                foreach (var workUnit in workUnits)
        //                {
        //                    var workUnitEnergyConsumption = new WorkUnitEnergyConsumptionDto();
        //                    List<EnergyConsumptionDto> energyConsumptions = new List<EnergyConsumptionDto>();

        //                    foreach (var energyId in energyIds)
        //                    {
        //                        var currentMeters = meters.Where(a => a.PhysicalModelId == workUnit.WorkUnitId && a.EnergyId == energyId).ToList();
        //                        if (currentMeters == null || currentMeters.Count <= 0)
        //                            continue;

        //                        var currentMeterIds = currentMeters.Select(a => a.MeterId).Distinct().ToList();

        //                        //拼接班次的时间
        //                        decimal comsumption = 0m;
        //                        foreach (var workShift in workShifts)
        //                        {
        //                            if (workShift.IsCrossDay == 1)
        //                            {
        //                                start = current.Date + workShift.StartTime.ToTimeSpan();
        //                                end = current.AddDays(1).Date + workShift.EndTime.ToTimeSpan();
        //                            }
        //                            else
        //                            {
        //                                start = current.Date + workShift.StartTime.ToTimeSpan();
        //                                end = current.Date + workShift.EndTime.ToTimeSpan();
        //                            }

        //                            comsumption += result.Where(a => currentMeterIds.Contains(a.MeterId) && a.SummaryDate >= start && a.SummaryDate < end).Sum(a => a.ConsVolume);
        //                        }

        //                        var energyConsumption = new EnergyConsumptionDto();
        //                        energyConsumption.EnergyId = currentMeters[0].EnergyId;
        //                        energyConsumption.EnergyCode = currentMeters[0].EnergyCode;
        //                        energyConsumption.EnergyName = currentMeters[0].EnergyName;
        //                        energyConsumption.EnergyImage = currentMeters[0].EnergyImage;
        //                        energyConsumption.UnitId = currentMeters[0].EnergyUnitId;
        //                        energyConsumption.UnitCode = currentMeters[0].UnitCode;
        //                        energyConsumption.UnitName = currentMeters[0].UnitName;
        //                        energyConsumption.Comsumption = comsumption;
        //                        energyConsumption.ThermalExchangeRate = currentMeters[0].ThermalExchangeRate;
        //                        energyConsumption.ThermalComsumption = comsumption * currentMeters[0].ThermalExchangeRate;
        //                        energyConsumption.ThermalUnitId = currentMeters[0].ThermalUnitId;
        //                        energyConsumption.ThermalUnitCode = currentMeters[0].ThermalUnitCode;
        //                        energyConsumption.ThermalUnitName = currentMeters[0].ThermalUnitName;
        //                        energyConsumption.Co2eqExchageRate = currentMeters[0].Co2eqExchageRate;
        //                        energyConsumption.Co2eqComsumption = comsumption * currentMeters[0].Co2eqExchageRate;
        //                        energyConsumption.Co2eqUnitId = currentMeters[0].Co2eqUnitId;
        //                        energyConsumption.Co2eqUnitCode = currentMeters[0].Co2eqUnitCode;
        //                        energyConsumption.Co2eqUnitName = currentMeters[0].Co2eqUnitName;

        //                        energyConsumptions.Add(energyConsumption);
        //                    }

        //                    workUnitEnergyConsumption.WorkUnitId = workUnit.WorkUnitId;
        //                    workUnitEnergyConsumption.WorkUnitCode = workUnit.WorkUnitCode;
        //                    workUnitEnergyConsumption.WorkUnitName = workUnit.WorkUnitName;
        //                    workUnitEnergyConsumption.ThermalComsumption = energyConsumptions.Sum(a => a.ThermalComsumption);
        //                    workUnitEnergyConsumption.Co2eqComsumption = energyConsumptions.Sum(a => a.Co2eqComsumption);
        //                    workUnitEnergyConsumption.EnergyConsumption = energyConsumptions;

        //                    workUnitEnergyConsumptions.Add(workUnitEnergyConsumption);
        //                }
        //            }
        //            else
        //            {
        //                foreach (var workUnit in workUnits)
        //                {
        //                    var workUnitEnergyConsumption = new WorkUnitEnergyConsumptionDto();
        //                    List<EnergyConsumptionDto> energyConsumptions = new List<EnergyConsumptionDto>();

        //                    foreach (var energyId in energyIds)
        //                    {
        //                        var currentMeters = meters.Where(a => a.PhysicalModelId == workUnit.WorkUnitId && a.EnergyId == energyId).ToList();
        //                        if (currentMeters == null || currentMeters.Count <= 0)
        //                            continue;

        //                        var currenMeterIds = currentMeters.Select(a => a.MeterId).Distinct().ToList();
        //                        var totalDiffValue = result.Where(a => currenMeterIds.Contains(a.MeterId) && a.SummaryDate >= start && a.SummaryDate < end).Sum(a => a.ConsVolume);

        //                        var energyConsumption = new EnergyConsumptionDto();
        //                        energyConsumption.EnergyId = currentMeters[0].EnergyId;
        //                        energyConsumption.EnergyCode = currentMeters[0].EnergyCode;
        //                        energyConsumption.EnergyName = currentMeters[0].EnergyName;
        //                        energyConsumption.EnergyImage = currentMeters[0].EnergyImage;
        //                        energyConsumption.UnitId = currentMeters[0].EnergyUnitId;
        //                        energyConsumption.UnitCode = currentMeters[0].UnitCode;
        //                        energyConsumption.UnitName = currentMeters[0].UnitName;
        //                        energyConsumption.Comsumption = totalDiffValue;
        //                        energyConsumption.ThermalExchangeRate = currentMeters[0].ThermalExchangeRate;
        //                        energyConsumption.ThermalComsumption = totalDiffValue * currentMeters[0].ThermalExchangeRate;
        //                        energyConsumption.ThermalUnitId = currentMeters[0].ThermalUnitId;
        //                        energyConsumption.ThermalUnitCode = currentMeters[0].ThermalUnitCode;
        //                        energyConsumption.ThermalUnitName = currentMeters[0].ThermalUnitName;
        //                        energyConsumption.Co2eqExchageRate = currentMeters[0].Co2eqExchageRate;
        //                        energyConsumption.Co2eqComsumption = totalDiffValue * currentMeters[0].Co2eqExchageRate;
        //                        energyConsumption.Co2eqUnitId = currentMeters[0].Co2eqUnitId;
        //                        energyConsumption.Co2eqUnitCode = currentMeters[0].Co2eqUnitCode;
        //                        energyConsumption.Co2eqUnitName = currentMeters[0].Co2eqUnitName;

        //                        energyConsumptions.Add(energyConsumption);
        //                    }

        //                    workUnitEnergyConsumption.WorkUnitId = workUnit.WorkUnitId;
        //                    workUnitEnergyConsumption.WorkUnitCode = workUnit.WorkUnitCode;
        //                    workUnitEnergyConsumption.WorkUnitName = workUnit.WorkUnitName;
        //                    workUnitEnergyConsumption.ThermalComsumption = energyConsumptions.Sum(a => a.ThermalComsumption);
        //                    workUnitEnergyConsumption.Co2eqComsumption = energyConsumptions.Sum(a => a.Co2eqComsumption);
        //                    workUnitEnergyConsumption.EnergyConsumption = energyConsumptions;

        //                    workUnitEnergyConsumptions.Add(workUnitEnergyConsumption);
        //                }
        //            }

        //            dailyEnergyConsumptionAnalysis.Day = current.ToString();
        //            dailyEnergyConsumptionAnalysis.TotalThermalComsumption = workUnitEnergyConsumptions.Sum(a => a.ThermalComsumption);
        //            dailyEnergyConsumptionAnalysis.TotalCo2eqComsumption = workUnitEnergyConsumptions.Sum(a => a.Co2eqComsumption);
        //            dailyEnergyConsumptionAnalysis.WorkUnitEnergyConsumption = workUnitEnergyConsumptions;

        //            dailyEnergyConsumptionAnalyses.Add(dailyEnergyConsumptionAnalysis);
        //        }

        //        return dailyEnergyConsumptionAnalyses;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        //public List<DailyEnergyConsumptionAnalysisDto> DailyAreaEnergyConsumption(int areaId, DateTime startTime, DateTime endTime)
        //{
        //    try
        //    {
        //        List<DailyEnergyConsumptionAnalysisDto> dailyEnergyConsumptionAnalyses = new List<DailyEnergyConsumptionAnalysisDto>();

        //        //?????????????
        //        var workShifts = _DbContext.WorkShift.ToList();

        //        //????areaId????0???????????????????????????
        //        var areas = _DbContext.Area.ToList();
        //        if (areaId > 0)
        //        {
        //            areas = areas.Where(a => a.AreaId == areaId).ToList();
        //        }

        //        var areaIDs = areas.Select(a => a.AreaId).ToList();

        //        //?????????????????
        //        var meters = (from a in _DbContext.MeterPhysicalRel
        //                      join b in _DbContext.Meter on a.MeterId equals b.MeterId
        //                      join c in _DbContext.Energy on b.EnergyId equals c.EnergyId
        //                      join d in _DbContext.Unit on c.EnergyUnitId equals d.UnitId
        //                      join e in _DbContext.Unit on c.ThermalUnitId equals e.UnitId
        //                      join f in _DbContext.Unit on c.Co2eqUnitId equals f.UnitId
        //                      where a.PhysicalModelType == 1001 && areaIDs.Contains(a.PhysicalModelId)
        //                      select new
        //                      {
        //                          a.PhysicalModelId,
        //                          a.MeterId,
        //                          b.EnergyId,
        //                          c.EnergyCode,
        //                          c.EnergyName,
        //                          c.EnergyImage,
        //                          c.EnergyUnitId,
        //                          d.UnitCode,
        //                          d.UnitName,
        //                          c.ThermalUnitId,
        //                          ThermalUnitCode = e.UnitCode,
        //                          ThermalUnitName = e.UnitName,
        //                          c.ThermalExchangeRate,
        //                          c.Co2eqUnitId,
        //                          Co2eqUnitCode = f.UnitCode,
        //                          Co2eqUnitName = f.UnitName,
        //                          c.Co2eqExchageRate,
        //                      }).ToList();

        //        if (meters == null || meters.Count <= 0)
        //        {
        //            return null;
        //        }

        //        //?????????�???????????????????????????
        //        var meterIds = meters.Select(a => a.MeterId).Distinct().ToList();
        //        var result = (from a in _DbContext.MeterEnergyConsHhrAgg
        //                      where meterIds.Contains(a.MeterId) && a.StatsDate >= DateOnly.FromDateTime(startTime) && a.StatsDate < DateOnly.FromDateTime(endTime.AddDays(2))
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          SummaryDate = a.StatsDate.ToDateTime(TimeOnly.MinValue),
        //                          ConsVolume = a.StatsValue,
        //                      }).ToList();

        //        //??????????????
        //        var energyIds = meters.Select(a => a.EnergyId).Distinct().ToList();

        //        //??????????????
        //        for (DateTime current = startTime; current <= endTime; current = current.AddDays(1))
        //        {
        //            DateTime start = current;
        //            DateTime end = current.AddDays(1);

        //            var dailyEnergyConsumptionAnalysis = new DailyEnergyConsumptionAnalysisDto();
        //            List<AreaEnergyConsumptionDto> areaEnergyConsumptions = new List<AreaEnergyConsumptionDto>();

        //            if (workShifts != null && workShifts.Count > 0)
        //            {
        //                foreach (var area in areas)
        //                {
        //                    var areaEnergyConsumption = new AreaEnergyConsumptionDto();
        //                    List<EnergyConsumptionDto> energyConsumptions = new List<EnergyConsumptionDto>();

        //                    foreach (var energyId in energyIds)
        //                    {
        //                        var currentMeters = meters.Where(a => a.PhysicalModelId == area.AreaId && a.EnergyId == energyId).ToList();
        //                        if (currentMeters == null || currentMeters.Count <= 0)
        //                            continue;

        //                        var currentMeterIds = currentMeters.Select(a => a.MeterId).Distinct().ToList();

        //                        //?????????
        //                        decimal comsumption = 0m;
        //                        foreach (var workShift in workShifts)
        //                        {
        //                            if (workShift.IsCrossDay == 1)
        //                            {
        //                                start = current.Date + workShift.StartTime.ToTimeSpan();
        //                                end = current.AddDays(1).Date + workShift.EndTime.ToTimeSpan();
        //                            }
        //                            else
        //                            {
        //                                start = current.Date + workShift.StartTime.ToTimeSpan();
        //                                end = current.Date + workShift.EndTime.ToTimeSpan();
        //                            }

        //                            comsumption += result.Where(a => currentMeterIds.Contains(a.MeterId) && a.SummaryDate >= start && a.SummaryDate < end).Sum(a => a.ConsVolume);
        //                        }

        //                        var energyConsumption = new EnergyConsumptionDto();
        //                        energyConsumption.EnergyId = currentMeters[0].EnergyId;
        //                        energyConsumption.EnergyCode = currentMeters[0].EnergyCode;
        //                        energyConsumption.EnergyName = currentMeters[0].EnergyName;
        //                        energyConsumption.EnergyImage = currentMeters[0].EnergyImage;
        //                        energyConsumption.UnitId = currentMeters[0].EnergyUnitId;
        //                        energyConsumption.UnitCode = currentMeters[0].UnitCode;
        //                        energyConsumption.UnitName = currentMeters[0].UnitName;
        //                        energyConsumption.Comsumption = comsumption;
        //                        energyConsumption.ThermalExchangeRate = currentMeters[0].ThermalExchangeRate;
        //                        energyConsumption.ThermalComsumption = comsumption * currentMeters[0].ThermalExchangeRate;
        //                        energyConsumption.ThermalUnitId = currentMeters[0].ThermalUnitId;
        //                        energyConsumption.ThermalUnitCode = currentMeters[0].ThermalUnitCode;
        //                        energyConsumption.ThermalUnitName = currentMeters[0].ThermalUnitName;
        //                        energyConsumption.Co2eqExchageRate = currentMeters[0].Co2eqExchageRate;
        //                        energyConsumption.Co2eqComsumption = comsumption * currentMeters[0].Co2eqExchageRate;
        //                        energyConsumption.Co2eqUnitId = currentMeters[0].Co2eqUnitId;
        //                        energyConsumption.Co2eqUnitCode = currentMeters[0].Co2eqUnitCode;
        //                        energyConsumption.Co2eqUnitName = currentMeters[0].Co2eqUnitName;

        //                        energyConsumptions.Add(energyConsumption);
        //                    }

        //                    areaEnergyConsumption.AreaId = area.AreaId;
        //                    areaEnergyConsumption.AreaCode = area.AreaCode;
        //                    areaEnergyConsumption.AreaName = area.AreaName;
        //                    areaEnergyConsumption.ThermalComsumption = energyConsumptions.Sum(a => a.ThermalComsumption);
        //                    areaEnergyConsumption.Co2eqComsumption = energyConsumptions.Sum(a => a.Co2eqComsumption);
        //                    areaEnergyConsumption.EnergyConsumption = energyConsumptions;

        //                    areaEnergyConsumptions.Add(areaEnergyConsumption);
        //                }
        //            }
        //            else
        //            {
        //                foreach (var area in areas)
        //                {
        //                    var areaEnergyConsumption = new AreaEnergyConsumptionDto();
        //                    List<EnergyConsumptionDto> energyConsumptions = new List<EnergyConsumptionDto>();

        //                    foreach (var energyId in energyIds)
        //                    {
        //                        var currentMeters = meters.Where(a => a.PhysicalModelId == area.AreaId && a.EnergyId == energyId).ToList();
        //                        if (currentMeters == null || currentMeters.Count <= 0)
        //                            continue;

        //                        var currentMeterIds = currentMeters.Select(a => a.MeterId).Distinct().ToList();
        //                        var totalDiffValue = result.Where(a => currentMeterIds.Contains(a.MeterId) && a.SummaryDate >= start && a.SummaryDate < end).Sum(a => a.ConsVolume);

        //                        var energyConsumption = new EnergyConsumptionDto();
        //                        energyConsumption.EnergyId = currentMeters[0].EnergyId;
        //                        energyConsumption.EnergyCode = currentMeters[0].EnergyCode;
        //                        energyConsumption.EnergyName = currentMeters[0].EnergyName;
        //                        energyConsumption.EnergyImage = currentMeters[0].EnergyImage;
        //                        energyConsumption.UnitId = currentMeters[0].EnergyUnitId;
        //                        energyConsumption.UnitCode = currentMeters[0].UnitCode;
        //                        energyConsumption.UnitName = currentMeters[0].UnitName;
        //                        energyConsumption.Comsumption = totalDiffValue;
        //                        energyConsumption.ThermalExchangeRate = currentMeters[0].ThermalExchangeRate;
        //                        energyConsumption.ThermalComsumption = totalDiffValue * currentMeters[0].ThermalExchangeRate;
        //                        energyConsumption.ThermalUnitId = currentMeters[0].ThermalUnitId;
        //                        energyConsumption.ThermalUnitCode = currentMeters[0].ThermalUnitCode;
        //                        energyConsumption.ThermalUnitName = currentMeters[0].ThermalUnitName;
        //                        energyConsumption.Co2eqExchageRate = currentMeters[0].Co2eqExchageRate;
        //                        energyConsumption.Co2eqComsumption = totalDiffValue * currentMeters[0].Co2eqExchageRate;
        //                        energyConsumption.Co2eqUnitId = currentMeters[0].Co2eqUnitId;
        //                        energyConsumption.Co2eqUnitCode = currentMeters[0].Co2eqUnitCode;
        //                        energyConsumption.Co2eqUnitName = currentMeters[0].Co2eqUnitName;

        //                        energyConsumptions.Add(energyConsumption);
        //                    }

        //                    areaEnergyConsumption.AreaId = area.AreaId;
        //                    areaEnergyConsumption.AreaCode = area.AreaCode;
        //                    areaEnergyConsumption.AreaName = area.AreaName;
        //                    areaEnergyConsumption.ThermalComsumption = energyConsumptions.Sum(a => a.ThermalComsumption);
        //                    areaEnergyConsumption.Co2eqComsumption = energyConsumptions.Sum(a => a.Co2eqComsumption);
        //                    areaEnergyConsumption.EnergyConsumption = energyConsumptions;

        //                    areaEnergyConsumptions.Add(areaEnergyConsumption);
        //                }
        //            }

        //            dailyEnergyConsumptionAnalysis.Day = current.ToString();
        //            dailyEnergyConsumptionAnalysis.TotalThermalComsumption = areaEnergyConsumptions.Sum(a => a.ThermalComsumption);
        //            dailyEnergyConsumptionAnalysis.TotalCo2eqComsumption = areaEnergyConsumptions.Sum(a => a.Co2eqComsumption);
        //            dailyEnergyConsumptionAnalysis.AreaEnergyConsumption = areaEnergyConsumptions;

        //            dailyEnergyConsumptionAnalyses.Add(dailyEnergyConsumptionAnalysis);
        //        }
        //        return dailyEnergyConsumptionAnalyses;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        #endregion
    }
}

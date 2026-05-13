using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IService;
using Scutum.Exceptions;

namespace Scutum.Service.SystemManagement
{
    public class DigitalEntityService : IDigitalEntityService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;

        public DigitalEntityService(IOptions<AppSettingArgs> settings, ScutumContext context)
        {
            _DbContext = context;
            _Appsetting = settings;
        }

        #region DigitalEntity

        public QueryResult<DigitalEntityTypeDto> GetDigitalEntityTypeList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.DigitalEntityType.AsNoTracking()
                            select new DigitalEntityTypeDto
                            {
                                DigitalEntityTypeId = a.DigitalEntityTypeId,
                                DigitalEntityTypeCode = a.DigitalEntityTypeCode,
                                DigitalEntityTypeName = a.DigitalEntityTypeName,
                                DigitalEntityTypeIcon = a.DigitalEntityTypeIcon,
                                DigitalEntityBizType = a.DigitalEntityBizType,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<DigitalEntityParamTypeDto> GetDigitalEntityParamTmplStructureByType(int digitalEntityTypeId)
        {
            try
            {
                var digitalEntityParamTypeIDs = _DbContext.DigitalEntityParamTmpl.Where(a => a.DigitalEntityTypeId == digitalEntityTypeId).Select(a => a.DigitalEntityParamTypeId).Distinct().ToList();

                var query = from a in _DbContext.DigitalEntityParamType.AsNoTracking()
                            where digitalEntityParamTypeIDs.Contains(a.DigitalEntityParamTypeId)
                            select new DigitalEntityParamTypeDto
                            {
                                DigitalEntityParamTypeId = a.DigitalEntityParamTypeId,
                                DigitalEntityParamTypeCode = a.DigitalEntityParamTypeCode,
                                DigitalEntityParamTypeName = a.DigitalEntityParamTypeName,
                                DigitalEntityParamTypeIcon = a.DigitalEntityParamTypeIcon,
                                DigitalEntityParamClass = (from aa in _DbContext.DigitalEntityParamClass.AsNoTracking()
                                                           where aa.DigitalEntityParamTypeId == a.DigitalEntityParamTypeId
                                                           select new DigitalEntityParamClassDto
                                                           {
                                                               DigitalEntityParamClassId = aa.DigitalEntityParamClassId,
                                                               DigitalEntityParamTypeId = aa.DigitalEntityParamTypeId,
                                                               DigitalEntityParamClassCode = aa.DigitalEntityParamClassCode,
                                                               DigitalEntityParamClassName = aa.DigitalEntityParamClassName,
                                                               DigitalEntityParamClassIcon = aa.DigitalEntityParamClassIcon,
                                                               DigitalEntityParamGroup = (from aaa in _DbContext.DigitalEntityParamGroup.AsNoTracking()
                                                                                          where aaa.DigitalEntityParamClassId == aa.DigitalEntityParamClassId
                                                                                          select new DigitalEntityParamGroupDto
                                                                                          {
                                                                                              DigitalEntityParamGroupId = aaa.DigitalEntityParamGroupId,
                                                                                              DigitalEntityParamClassId = aaa.DigitalEntityParamClassId,
                                                                                              DigitalEntityParamGroupCode = aaa.DigitalEntityParamGroupCode,
                                                                                              DigitalEntityParamGroupName = aaa.DigitalEntityParamGroupName,
                                                                                              DigitalEntityParamGroupIcon = aaa.DigitalEntityParamGroupIcon,
                                                                                          }).ToList(),
                                                               DigitalEntityParamAttr = (from aab in _DbContext.DigitalEntityParamAttr.AsNoTracking()
                                                                                         where aab.DigitalEntityParamClassId == aa.DigitalEntityParamClassId
                                                                                         select new DigitalEntityParamAttrDto
                                                                                         {
                                                                                             DigitalEntityParamAttrId = aab.DigitalEntityParamAttrId,
                                                                                             DigitalEntityParamClassId = aab.DigitalEntityParamClassId,
                                                                                             DigitalEntityParamAttrCode = aab.DigitalEntityParamAttrCode,
                                                                                             DigitalEntityParamAttrName = aab.DigitalEntityParamAttrName,
                                                                                             DigitalEntityParamAttrIcon = aab.DigitalEntityParamAttrIcon,
                                                                                         }).ToList(),
                                                           }).ToList(),
                            };

                return query.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<DigitalEntityParamTmplDto> GeDigitalEntityParamTmplByType(int digitalEntityTypeId)
        {
            try
            {
                var query = from a in _DbContext.DigitalEntityParamTmpl.AsNoTracking()
                            join b in _DbContext.Param.AsNoTracking() on a.ParamId equals b.ParamId
                            where a.DigitalEntityTypeId == digitalEntityTypeId
                            select new DigitalEntityParamTmplDto
                            {
                                DigitalEntityParamTmplId = a.DigitalEntityParamTmplId,
                                DigitalEntityTypeId = a.DigitalEntityTypeId,
                                DigitalEntityParamTypeId = a.DigitalEntityParamTypeId,
                                DigitalEntityParamClassId = a.DigitalEntityParamClassId,
                                DigitalEntityParamGroupId = a.DigitalEntityParamGroupId,
                                DigitalEntityParamAttrId = a.DigitalEntityParamAttrId,
                                ParamId = a.ParamId,
                                ParamCode = b.ParamCode,
                                ParamName = b.ParamName,
                                IsKey = a.IsKey
                            };

                return query.OrderBy(a => a.DigitalEntityParamClassId).OrderBy(a => a.DigitalEntityParamAttrId).OrderBy(a => a.DigitalEntityParamGroupId).ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveDigitalEntityParamItem(int digitalEntityId, List<DigitalEntityParamItemDto> digitalEntityParamItems)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //��ѯ�ɵ���ϸ
                    var paramItems = _DbContext.DigitalEntityParamItem.Where(a => a.DigitalEntityId == digitalEntityId).ToList();

                    //�Ѿ���ϸΪĿ��ȡ��ɾ����ϸ
                    foreach (var itemOld in paramItems)
                    {
                        if (!digitalEntityParamItems.Any(m => m.DigitalEntityParamItemId == itemOld.DigitalEntityParamItemId))
                        {
                            _DbContext.DigitalEntityParamItem.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    //������ϸΪĿ��ִ�����������
                    if (digitalEntityParamItems != null && digitalEntityParamItems.Count > 0)
                    {
                        foreach (var item in digitalEntityParamItems)
                        {
                            var digitalEntityParamItem = paramItems.FirstOrDefault(m => m.DigitalEntityParamItemId == item.DigitalEntityParamItemId);
                            if (digitalEntityParamItem == null)
                            {
                                var model = new DigitalEntityParamItem()
                                {
                                    DigitalEntityParamItemId = 0,
                                    DigitalEntityId = digitalEntityId,
                                    ParamId = item.ParamId,
                                    TagId = item.TagId,
                                };
                                _DbContext.DigitalEntityParamItem.Add(model);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                digitalEntityParamItem.ParamId = item.ParamId;
                                digitalEntityParamItem.TagId = item.TagId;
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

        public List<DigitalEntityParamItemDto> GetDigitalEntityParamItemByDigitalEntity(int digitalEntityId)
        {
            try
            {
                var query = from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                            join b in _DbContext.Param.AsNoTracking() on a.ParamId equals b.ParamId
                            join c in _DbContext.Tag.AsNoTracking() on a.TagId equals c.TagId
                            join d in _DbContext.Device.AsNoTracking() on c.DeviceId equals d.DeviceId
                            join e in _DbContext.Channel.AsNoTracking() on d.ChannelId equals e.ChannelId
                            where a.DigitalEntityId == digitalEntityId
                            select new DigitalEntityParamItemDto
                            {
                                DigitalEntityParamItemId = a.DigitalEntityParamItemId,
                                DigitalEntityId = a.DigitalEntityId,
                                ParamId = a.ParamId,
                                ParamCode = b.ParamCode,
                                ParamName = b.ParamName,
                                TagId = a.TagId,
                                TagName = c.TagName,
                                TagFullName = c.TagTopic == "" ? (e.ChannelName + "." + d.DeviceName + "." + c.TagName) : (e.ChannelName + "." + d.DeviceName + "." + c.TagTopic + "." + c.TagName),
                            };
                var list = query.ToList();
                return list;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<DigitalEntityParamItemDto> GetDigitalEntityParamItemByParamType(int digitalEntityId, int digitalEntityParamTypeId)
        {
            try
            {
                var query = from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                            join b in _DbContext.Param.AsNoTracking() on a.ParamId equals b.ParamId
                            join c in _DbContext.Tag.AsNoTracking() on a.TagId equals c.TagId
                            join d in _DbContext.Device.AsNoTracking() on c.DeviceId equals d.DeviceId
                            join e in _DbContext.Channel.AsNoTracking() on d.ChannelId equals e.ChannelId
                            join f in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals f.ParamId
                            where a.DigitalEntityId == digitalEntityId && f.DigitalEntityParamTypeId == digitalEntityParamTypeId
                            select new DigitalEntityParamItemDto
                            {
                                DigitalEntityParamItemId = a.DigitalEntityParamItemId,
                                DigitalEntityParamTypeId = f.DigitalEntityParamTypeId,
                                DigitalEntityId = a.DigitalEntityId,
                                ParamId = a.ParamId,
                                ParamCode = b.ParamCode,
                                ParamName = b.ParamName,
                                TagId = a.TagId,
                                TagName = c.TagName,
                                TagFullName = c.TagTopic == "" ? (e.ChannelName + "." + d.DeviceName + "." + c.TagName) : (e.ChannelName + "." + d.DeviceName + "." + c.TagTopic + "." + c.TagName),
                             };
                var list = query.ToList();
                return list;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region Prop

        public void CreateProp(PropDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new Prop()
                    {
                        PropId = entity.PropId,
                        PropCode = entity.PropCode,
                        PropName = entity.PropName,
                        PropType = entity.PropType,
                        PropBizType = entity.PropBizType,
                        ValueType = entity.ValueType,
                        ValuePrecision = entity.ValuePrecision,
                        ValueDefault = entity.ValueDefault,
                        DataType = entity.DataType,
                        DataMeasure = entity.DataMeasure,
                        DataSrcType = entity.DataSrcType,
                        Memo = entity.Memo
                    };
                    _DbContext.Prop.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.PropDict != null && entity.PropDict.Count > 0)
                    {
                        foreach (var item in entity.PropDict)
                        {
                            var propDict = new PropDict
                            {
                                PropDictId = 0,
                                PropId = model.PropId,
                                PropKey = item.PropKey,
                                PropValue = item.PropValue
                            };
                            _DbContext.PropDict.Add(propDict);
                            _DbContext.SaveChanges();
                        }
                    }

                    if (entity.PropRange != null && entity.PropRange.Count > 0)
                    {
                        foreach (var item in entity.PropRange)
                        {
                            var propRange = new PropRange
                            {
                                PropRangeId = 0,
                                PropId = model.PropId,
                                PropKey = item.PropKey,
                                PropStdValue = item.PropStdValue,
                                PropMinValue = item.PropMinValue,
                                PropMaxValue = item.PropMaxValue
                            };
                            _DbContext.PropRange.Add(propRange);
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

        public void UpdateProp(PropDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Prop.Find(entity.PropId);
                    //�����Լ��
                    if (model == null)
                        throw new BusinessException("Service.OrderNo_RecordNotExist");

                    model.PropCode = entity.PropCode;
                    model.PropName = entity.PropName;
                    model.PropType = entity.PropType;
                    model.PropBizType = entity.PropBizType;
                    model.ValueType = entity.ValueType;
                    model.ValuePrecision = entity.ValuePrecision;
                    model.ValueDefault = entity.ValueDefault;
                    model.DataType = entity.DataType;
                    model.DataMeasure = entity.DataMeasure;
                    model.DataSrcType = entity.DataSrcType;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    _DbContext.PropDict.RemoveRange(_DbContext.PropDict.Where(a => a.PropId == model.PropId));
                    _DbContext.SaveChanges();

                    if (entity.PropDict != null && entity.PropDict.Count > 0)
                    {
                        foreach (var item in entity.PropDict)
                        {
                            var propDict = new PropDict
                            {
                                PropDictId = 0,
                                PropId = model.PropId,
                                PropKey = item.PropKey,
                                PropValue = item.PropValue
                            };
                            _DbContext.PropDict.Add(propDict);
                            _DbContext.SaveChanges();
                        }
                    }

                    _DbContext.PropRange.RemoveRange(_DbContext.PropRange.Where(a => a.PropId == model.PropId));
                    _DbContext.SaveChanges();

                    if (entity.PropRange != null && entity.PropRange.Count > 0)
                    {
                        foreach (var item in entity.PropRange)
                        {
                            var propRange = new PropRange
                            {
                                PropRangeId = 0,
                                PropId = model.PropId,
                                PropKey = item.PropKey,
                                PropStdValue = item.PropStdValue,
                                PropMinValue = item.PropMinValue,
                                PropMaxValue = item.PropMaxValue
                            };
                            _DbContext.PropRange.Add(propRange);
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

        public void DeletePropById(int id)
        {
            try
            {
                var model = _DbContext.Prop.Find(id);
                //�����Լ��
                if (model == null)
                    throw new BusinessException("Service.OrderNo_RecordNotExist");

                _DbContext.PropRange.RemoveRange(_DbContext.PropRange.Where(a => a.PropId == model.PropId));
                _DbContext.SaveChanges();

                _DbContext.PropDict.RemoveRange(_DbContext.PropDict.Where(a => a.PropId == model.PropId));
                _DbContext.SaveChanges();

                _DbContext.Prop.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public PropDto GetPropById(int id)
        {
            try
            {
                var query = from p in _DbContext.Prop
                            where p.PropId == id
                            select new PropDto
                            {
                                PropId = p.PropId,
                                PropCode = p.PropCode,
                                PropName = p.PropName,
                                PropType = p.PropType,
                                PropBizType = p.PropBizType,
                                ValueType = p.ValueType,
                                ValuePrecision = p.ValuePrecision,
                                ValueDefault = p.ValueDefault,
                                DataType = p.DataType,
                                DataMeasure = p.DataMeasure,
                                DataSrcType = p.DataSrcType,
                                Memo = p.Memo,
                                PropDict = (from a in _DbContext.PropDict.AsNoTracking()
                                            where a.PropId == p.PropId
                                            select new PropDictDto
                                            {
                                                PropDictId = a.PropDictId,
                                                PropId = a.PropId,
                                                PropKey = a.PropKey,
                                                PropValue = a.PropValue
                                            }).ToList(),
                                PropRange = (from b in _DbContext.PropRange.AsNoTracking()
                                             where b.PropId == p.PropId
                                             select new PropRangeDto
                                             {
                                                 PropRangeId = b.PropRangeId,
                                                 PropId = b.PropId,
                                                 PropKey = b.PropKey,
                                                 PropStdValue = b.PropStdValue,
                                                 PropMinValue = b.PropMinValue,
                                                 PropMaxValue = b.PropMaxValue
                                             }).ToList()
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.OrderNo_RecordNotExist");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<PropDto> GetPropList(QueryCondition queryCondition)
        {
            try
            {
                var query = from p in _DbContext.Prop
                            select new PropDto
                            {
                                PropId = p.PropId,
                                PropCode = p.PropCode,
                                PropName = p.PropName,
                                PropType = p.PropType,
                                PropBizType = p.PropBizType,
                                ValueType = p.ValueType,
                                ValuePrecision = p.ValuePrecision,
                                ValueDefault = p.ValueDefault,
                                DataType = p.DataType,
                                DataMeasure = p.DataMeasure,
                                DataSrcType = p.DataSrcType,
                                Memo = p.Memo,
                                PropDict = (from a in _DbContext.PropDict.AsNoTracking()
                                            where a.PropId == p.PropId
                                            select new PropDictDto
                                            {
                                                PropDictId = a.PropDictId,
                                                PropId = a.PropId,
                                                PropKey = a.PropKey,
                                                PropValue = a.PropValue
                                            }).ToList(),
                                PropRange = (from b in _DbContext.PropRange.AsNoTracking()
                                             where b.PropId == p.PropId
                                             select new PropRangeDto
                                             {
                                                 PropRangeId = b.PropRangeId,
                                                 PropId = b.PropId,
                                                 PropKey = b.PropKey,
                                                 PropStdValue = b.PropStdValue,
                                                 PropMinValue = b.PropMinValue,
                                                 PropMaxValue = b.PropMaxValue
                                             }).ToList()
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region Param

        public void CreateParam(ParamDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new Param()
                    {
                        ParamId = entity.ParamId,
                        ParamCode = entity.ParamCode,
                        ParamName = entity.ParamName,
                        ParamType = entity.ParamType,
                        ParamBizType = entity.ParamBizType,
                        ValueType = entity.ValueType,
                        ValuePrecision = entity.ValuePrecision,
                        ValueDefault = entity.ValueDefault,
                        DataType = entity.DataType,
                        DataMeasure = entity.DataMeasure,
                        DataSrcType = entity.DataSrcType,
                        Memo = entity.Memo
                    };
                    _DbContext.Param.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.ParamDict != null && entity.ParamDict.Count > 0)
                    {
                        foreach (var item in entity.ParamDict)
                        {
                            var paramDict = new ParamDict
                            {
                                ParamDictId = 0,
                                ParamId = model.ParamId,
                                ParamKey = item.ParamKey,
                                ParamValue = item.ParamValue
                            };
                            _DbContext.ParamDict.Add(paramDict);
                            _DbContext.SaveChanges();
                        }
                    }

                    if (entity.ParamRange != null && entity.ParamRange.Count > 0)
                    {
                        foreach (var item in entity.ParamRange)
                        {
                            var paramRange = new ParamRange
                            {
                                ParamRangeId = 0,
                                ParamId = model.ParamId,
                                ParamKey = item.ParamKey,
                                ParamStdValue = item.ParamStdValue,
                                ParamMinValue = item.ParamMinValue,
                                ParamMaxValue = item.ParamMaxValue
                            };
                            _DbContext.ParamRange.Add(paramRange);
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

        public void UpdateParam(ParamDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Param.Find(entity.ParamId);
                    //�����Լ��
                    if (model == null)
                        throw new BusinessException("Service.OrderNo_RecordNotExist");

                    model.ParamCode = entity.ParamCode;
                    model.ParamName = entity.ParamName;
                    model.ParamType = entity.ParamType;
                    model.ParamBizType = entity.ParamBizType;
                    model.ValueType = entity.ValueType;
                    model.ValuePrecision = entity.ValuePrecision;
                    model.ValueDefault = entity.ValueDefault;
                    model.DataType = entity.DataType;
                    model.DataMeasure = entity.DataMeasure;
                    model.DataSrcType = entity.DataSrcType;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    _DbContext.ParamDict.RemoveRange(_DbContext.ParamDict.Where(a => a.ParamId == model.ParamId));
                    _DbContext.SaveChanges();

                    if (entity.ParamDict != null && entity.ParamDict.Count > 0)
                    {
                        foreach (var item in entity.ParamDict)
                        {
                            var paramDict = new ParamDict
                            {
                                ParamDictId = 0,
                                ParamId = model.ParamId,
                                ParamKey = item.ParamKey,
                                ParamValue = item.ParamValue
                            };
                            _DbContext.ParamDict.Add(paramDict);
                            _DbContext.SaveChanges();
                        }
                    }

                    _DbContext.ParamRange.RemoveRange(_DbContext.ParamRange.Where(a => a.ParamId == model.ParamId));
                    _DbContext.SaveChanges();

                    if (entity.ParamRange != null && entity.ParamRange.Count > 0)
                    {
                        foreach (var item in entity.ParamRange)
                        {
                            var paramRange = new ParamRange
                            {
                                ParamRangeId = 0,
                                ParamId = model.ParamId,
                                ParamKey = item.ParamKey,
                                ParamStdValue = item.ParamStdValue,
                                ParamMinValue = item.ParamMinValue,
                                ParamMaxValue = item.ParamMaxValue
                            };
                            _DbContext.ParamRange.Add(paramRange);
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

        public void DeleteParamById(int id)
        {
            try
            {
                var model = _DbContext.Param.Find(id);
                //�����Լ��
                if (model == null)
                    throw new BusinessException("Service.OrderNo_RecordNotExist");

                _DbContext.ParamRange.RemoveRange(_DbContext.ParamRange.Where(a => a.ParamId == model.ParamId));
                _DbContext.SaveChanges();

                _DbContext.ParamDict.RemoveRange(_DbContext.ParamDict.Where(a => a.ParamId == model.ParamId));
                _DbContext.SaveChanges();

                _DbContext.Param.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ParamDto GetParamById(int id)
        {
            try
            {
                var query = from p in _DbContext.Param
                            where p.ParamId == id
                            select new ParamDto
                            {
                                ParamId = p.ParamId,
                                ParamCode = p.ParamCode,
                                ParamName = p.ParamName,
                                ParamType = p.ParamType,
                                ParamBizType = p.ParamBizType,
                                ValueType = p.ValueType,
                                ValuePrecision = p.ValuePrecision,
                                ValueDefault = p.ValueDefault,
                                DataType = p.DataType,
                                DataMeasure = p.DataMeasure,
                                DataSrcType = p.DataSrcType,
                                Memo = p.Memo,
                                ParamDict = (from a in _DbContext.ParamDict.AsNoTracking()
                                             where a.ParamId == p.ParamId
                                             select new ParamDictDto
                                             {
                                                 ParamDictId = a.ParamDictId,
                                                 ParamId = a.ParamId,
                                                 ParamKey = a.ParamKey,
                                                 ParamValue = a.ParamValue
                                             }).ToList(),
                                ParamRange = (from b in _DbContext.ParamRange.AsNoTracking()
                                              where b.ParamId == p.ParamId
                                              select new ParamRangeDto
                                              {
                                                  ParamRangeId = b.ParamRangeId,
                                                  ParamId = b.ParamId,
                                                  ParamKey = b.ParamKey,
                                                  ParamStdValue = b.ParamStdValue,
                                                  ParamMinValue = b.ParamMinValue,
                                                  ParamMaxValue = b.ParamMaxValue
                                              }).ToList()
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.OrderNo_RecordNotExist");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ParamDto> GetParamList(QueryCondition queryCondition)
        {
            try
            {
                var query = from p in _DbContext.Param
                            select new ParamDto
                            {
                                ParamId = p.ParamId,
                                ParamCode = p.ParamCode,
                                ParamName = p.ParamName,
                                ParamType = p.ParamType,
                                ParamBizType = p.ParamBizType,
                                ValueType = p.ValueType,
                                ValuePrecision = p.ValuePrecision,
                                ValueDefault = p.ValueDefault,
                                DataType = p.DataType,
                                DataMeasure = p.DataMeasure,
                                DataSrcType = p.DataSrcType,
                                Memo = p.Memo,
                                ParamDict = (from a in _DbContext.ParamDict.AsNoTracking()
                                             where a.ParamId == p.ParamId
                                             select new ParamDictDto
                                             {
                                                 ParamDictId = a.ParamDictId,
                                                 ParamId = a.ParamId,
                                                 ParamKey = a.ParamKey,
                                                 ParamValue = a.ParamValue
                                             }).ToList(),
                                ParamRange = (from b in _DbContext.ParamRange.AsNoTracking()
                                              where b.ParamId == p.ParamId
                                              select new ParamRangeDto
                                              {
                                                  ParamRangeId = b.ParamRangeId,
                                                  ParamId = b.ParamId,
                                                  ParamKey = b.ParamKey,
                                                  ParamStdValue = b.ParamStdValue,
                                                  ParamMinValue = b.ParamMinValue,
                                                  ParamMaxValue = b.ParamMaxValue
                                              }).ToList()
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion
    }
}

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class AlarmingService : IAlarmingService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;

        public AlarmingService(ScutumContext context, IOptions<AppSettingArgs> settings)
        {
            _DbContext = context;
            _Appsetting = settings;
        }

        public void CreateAlarm(AlarmDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断报警来源类型（分为Param;Andon;Kpi）
                    if (!(entity.AlarmSourceType == (int)AlarmSourceType.Param || entity.AlarmSourceType == (int)AlarmSourceType.Andon || entity.AlarmSourceType == (int)AlarmSourceType.KPI))
                    {
                        throw new BusinessException("报警来源类型不存在，请检查。");
                    }

                    // 创建报警来源
                    var alarmSource = new AlarmSource()
                    {
                        AlarmSourceId = 0,
                        AlarmSourceType = entity.AlarmSourceType,
                        AlarmSourceName = entity.AlarmSourceName ?? "",
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.AlarmSource.Add(alarmSource);
                    _DbContext.SaveChanges();

                    switch (entity.AlarmSourceType)
                    {
                        case (int)AlarmSourceType.Param:
                            if (entity.ParamAlarmSetting == null)
                            {
                                throw new BusinessException("参数报警设置不存在，请检查。");
                            }

                            if (entity.ParamAlarmSetting.ParamSource == (int)ParamAlarmSource.Equipment) // 设备参数报警
                            {
                                // 判断设备是否存在
                                var eq = _DbContext.Eq.Find(entity.ParamAlarmSetting.ParamSourceId);
                                if (eq == null)
                                {
                                    throw new BusinessException("设备不存在，请检查。");
                                }

                                // 判断设备参数是否存在
                                if (!_DbContext.DigitalEntityParamItem.Any(m => m.DigitalEntityId == eq.DigitalEntityId && m.ParamId == entity.ParamAlarmSetting.ParamId))
                                {
                                    throw new BusinessException("设备参数不存在，请检查。");
                                }

                                var eqParamAlarmSetting = new ParamAlarmSetting()
                                {
                                    ParamAlarmSettingId = 0,
                                    AlarmSourceId = alarmSource.AlarmSourceId,
                                    ParamSource = entity.ParamAlarmSetting.ParamSource,
                                    ParamSourceId = entity.ParamAlarmSetting.ParamSourceId,
                                    ParamId = entity.ParamAlarmSetting.ParamId,
                                    CompareMethod = entity.ParamAlarmSetting.CompareMethod,
                                    Threshold = entity.ParamAlarmSetting.Threshold
                                };
                                _DbContext.ParamAlarmSetting.Add(eqParamAlarmSetting);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                throw new BusinessException("其他类型的参数报警设置暂不支持。");
                            }
                            break;
                        case (int)AlarmSourceType.Andon://Andon
                            if (entity.AndonAlarmSetting == null)
                            {
                                throw new BusinessException("安灯报警设置不存在，请检查。");
                            }

                            if (entity.AndonAlarmSetting.ParamSource == (int)AndonAlarmSource.Equipment)// 设备安灯报警
                            {
                                // 判断设备是否存在
                                var eq = _DbContext.Eq.Find(entity.AndonAlarmSetting.ParamSourceId);
                                if (eq == null)
                                {
                                    throw new BusinessException("设备不存在，请检查。");
                                }

                                // 判断设备安灯是否存在
                                if (!_DbContext.DigitalEntityParamItem.Any(m => m.DigitalEntityId == eq.DigitalEntityId && m.ParamId == entity.AndonAlarmSetting.ParamId))
                                {
                                    throw new BusinessException("设备安灯不存在，请检查。");
                                }

                                var andonAlarmSetting = new AndonAlarmSetting()
                                {
                                    AndonAlarmSettingId = 0,
                                    AlarmSourceId = alarmSource.AlarmSourceId,
                                    ParamSource = entity.AndonAlarmSetting.ParamSource,
                                    ParamSourceId = entity.AndonAlarmSetting.ParamSourceId,
                                    ParamId = entity.AndonAlarmSetting.ParamId,
                                    CompareMethod = entity.AndonAlarmSetting.CompareMethod,
                                    Threshold = entity.AndonAlarmSetting.Threshold,
                                    AndonTypeId = entity.AndonAlarmSetting.AndonTypeId,
                                };
                                _DbContext.AndonAlarmSetting.Add(andonAlarmSetting);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                throw new BusinessException("其他类型的安灯报警设置暂不支持。");
                            }
                            break;
                        case (int)AlarmSourceType.KPI://KPI
                            break;
                        default:
                            break;
                    }

                    // 创建报警
                    var alarm = new Alarm()
                    {
                        AlarmId = 0,
                        AlarmSourceId = alarmSource.AlarmSourceId,
                        AlarmType = entity.AlarmType,
                    };
                    _DbContext.Alarm.Add(alarm);
                    _DbContext.SaveChanges();

                    if (entity.AlarmPolicy != null && entity.AlarmPolicy.Count > 0)
                    {
                        foreach (var policy in entity.AlarmPolicy)
                        {
                            var alarmPolicy = new AlarmPolicy()
                            {
                                AlarmPolicyId = 0,
                                AlarmId = alarm.AlarmId,
                                TriggerType = policy.TriggerType,
                                TriggerThreshold = policy.TriggerThreshold
                            };
                            _DbContext.AlarmPolicy.Add(alarmPolicy);
                            _DbContext.SaveChanges();

                            if (policy.CrossRptPolicy != null && policy.CrossRptPolicy.Count > 0)
                            {
                                foreach (var crp in policy.CrossRptPolicy)
                                {
                                    var crossRptPolicy = new CrossRptPolicy()
                                    {
                                        CrossRptPolicyId = 0,
                                        AlarmPolicyId = alarmPolicy.AlarmPolicyId,
                                        UserId = crp.UserId
                                    };
                                    _DbContext.CrossRptPolicy.Add(crossRptPolicy);
                                    _DbContext.SaveChanges();
                                }
                            }

                            if (policy.HaltExecPolicy != null && policy.HaltExecPolicy.Count > 0)
                            {
                                foreach (var hep in policy.HaltExecPolicy)
                                {
                                    var haltExecPolicy = new HaltExecPolicy()
                                    {
                                        HaltExecPolicyId = 0,
                                        AlarmPolicyId = alarmPolicy.AlarmPolicyId,
                                        TagId = hep.TagId,
                                        TagValue = hep.TagValue
                                    };
                                    _DbContext.HaltExecPolicy.Add(haltExecPolicy);
                                    _DbContext.SaveChanges();
                                }
                            }
                        }
                    }

                    if (entity.AlarmMsgHandler != null && entity.AlarmMsgHandler.Count > 0)
                    {
                        foreach (var handler in entity.AlarmMsgHandler)
                        {
                            if (handler.AlarmMsgToUser == null || handler.AlarmMsgToUser.Count == 0)
                            {
                                throw new BusinessException("请设置推送用户");
                            }

                            var alarmMsgHandler = new AlarmMsgHandler()
                            {
                                AlarmMsgHandlerId = 0,
                                AlarmId = alarm.AlarmId,
                                MsgBizTypeId = handler.MsgBizTypeId,
                                MsgType = handler.MsgType,
                                MsgGrade = handler.MsgGrade,
                                MsgTitleFormat = handler.MsgTitleFormat,
                                MsgContentFormat = handler.MsgContentFormat,
                            };
                            _DbContext.AlarmMsgHandler.Add(alarmMsgHandler);
                            _DbContext.SaveChanges();

                            if (handler.AlarmMsgToUser != null && handler.AlarmMsgToUser.Count > 0)
                            {
                                foreach (var user in handler.AlarmMsgToUser)
                                {
                                    var alarmMsgToUser = new AlarmMsgToUser()
                                    {
                                        Id = 0,
                                        AlarmMsgHandlerId = alarmMsgHandler.AlarmMsgHandlerId,
                                        UserId = user.UserId
                                    };
                                    _DbContext.AlarmMsgToUser.Add(alarmMsgToUser);
                                    _DbContext.SaveChanges();
                                }
                            }
                        }
                    }

                    if (entity.AlarmIoHandler != null && entity.AlarmIoHandler.Count > 0)
                    {
                        foreach (var handler in entity.AlarmIoHandler)
                        {
                            if (!(handler.TagId > 0))
                            {
                                throw new BusinessException("请设置IO触发点位");
                            }

                            var alarmIoHandler = new AlarmIoHandler()
                            {
                                AlarmIoHandlerId = 0,
                                AlarmId = alarm.AlarmId,
                                TagId = handler.TagId,
                                TagValue = handler.TagValue
                            };
                            _DbContext.AlarmIoHandler.Add(alarmIoHandler);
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

        public void UpdateAlarm(AlarmDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var alarm = _DbContext.Alarm
                        .Include(a => a.AlarmPolicy)
                        .Include(a => a.AlarmMsgHandler)
                        .Include(a => a.AlarmIoHandler)
                        .FirstOrDefault(a => a.AlarmId == entity.AlarmId);
                    if (alarm == null)
                        throw new BusinessException("记录不存在");

                    alarm.AlarmType = entity.AlarmType;
                    _DbContext.SaveChanges();

                    if (entity.ParamAlarmSetting != null)
                    {
                        var paramAlarmSetting = _DbContext.ParamAlarmSetting.FirstOrDefault(a => a.ParamAlarmSettingId == entity.ParamAlarmSetting.ParamAlarmSettingId);
                        if (paramAlarmSetting != null)
                        {
                            paramAlarmSetting.ParamSource = entity.ParamAlarmSetting.ParamSource;
                            paramAlarmSetting.ParamSourceId = entity.ParamAlarmSetting.ParamSourceId;
                            paramAlarmSetting.ParamId = entity.ParamAlarmSetting.ParamId;
                            paramAlarmSetting.CompareMethod = entity.ParamAlarmSetting.CompareMethod;
                            paramAlarmSetting.Threshold = entity.ParamAlarmSetting.Threshold;
                            _DbContext.SaveChanges();
                        }
                    }

                    if (entity.AndonAlarmSetting != null)
                    {
                        var andonAlarmSetting = _DbContext.AndonAlarmSetting.FirstOrDefault(a => a.AndonAlarmSettingId == entity.AndonAlarmSetting.AndonAlarmSettingId);
                        if (andonAlarmSetting != null)
                        {
                            andonAlarmSetting.ParamSource = entity.AndonAlarmSetting.ParamSource;
                            andonAlarmSetting.ParamSourceId = entity.AndonAlarmSetting.ParamSourceId;
                            andonAlarmSetting.ParamId = entity.AndonAlarmSetting.ParamId;
                            andonAlarmSetting.CompareMethod = entity.AndonAlarmSetting.CompareMethod;
                            andonAlarmSetting.Threshold = entity.AndonAlarmSetting.Threshold;
                            andonAlarmSetting.AndonTypeId = entity.AndonAlarmSetting.AndonTypeId;
                            _DbContext.SaveChanges();
                        }
                    }

                    foreach (var itemOld in alarm.AlarmPolicy)
                    {
                        if (!entity.AlarmPolicy.Any(w => w.AlarmPolicyId == itemOld.AlarmPolicyId))
                        {
                            _DbContext.CrossRptPolicy.RemoveRange(_DbContext.CrossRptPolicy.Where(a => a.AlarmPolicyId == itemOld.AlarmPolicyId));
                            _DbContext.HaltExecPolicy.RemoveRange(_DbContext.HaltExecPolicy.Where(a => a.AlarmPolicyId == itemOld.AlarmPolicyId));
                            _DbContext.AlarmPolicy.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.AlarmPolicy != null && entity.AlarmPolicy.Count > 0)
                    {
                        foreach (var policy in entity.AlarmPolicy)
                        {
                            var aPolicy = alarm.AlarmPolicy.FirstOrDefault(a => a.AlarmPolicyId == policy.AlarmPolicyId);
                            if (aPolicy == null)
                            {
                                var alarmPolicy = new AlarmPolicy()
                                {
                                    AlarmPolicyId = 0,
                                    AlarmId = alarm.AlarmId,
                                    TriggerType = policy.TriggerType,
                                    TriggerThreshold = policy.TriggerThreshold
                                };
                                _DbContext.AlarmPolicy.Add(alarmPolicy);
                                _DbContext.SaveChanges();

                                if (policy.CrossRptPolicy != null && policy.CrossRptPolicy.Count > 0)
                                {
                                    foreach (var crp in policy.CrossRptPolicy)
                                    {
                                        var crossRptPolicy = new CrossRptPolicy()
                                        {
                                            CrossRptPolicyId = 0,
                                            AlarmPolicyId = alarmPolicy.AlarmPolicyId,
                                            UserId = crp.UserId
                                        };
                                        _DbContext.CrossRptPolicy.Add(crossRptPolicy);
                                        _DbContext.SaveChanges();
                                    }
                                }

                                if (policy.HaltExecPolicy != null && policy.HaltExecPolicy.Count > 0)
                                {
                                    foreach (var hep in policy.HaltExecPolicy)
                                    {
                                        var haltExecPolicy = new HaltExecPolicy()
                                        {
                                            HaltExecPolicyId = 0,
                                            AlarmPolicyId = alarmPolicy.AlarmPolicyId,
                                            TagId = hep.TagId,
                                            TagValue = hep.TagValue
                                        };
                                        _DbContext.HaltExecPolicy.Add(haltExecPolicy);
                                        _DbContext.SaveChanges();
                                    }
                                }
                            }
                            else
                            {
                                aPolicy.CrossRptPolicy = _DbContext.CrossRptPolicy.Where(a => a.AlarmPolicyId == policy.AlarmPolicyId).ToList();
                                aPolicy.HaltExecPolicy = _DbContext.HaltExecPolicy.Where(a => a.AlarmPolicyId == policy.AlarmPolicyId).ToList();

                                aPolicy.TriggerType = policy.TriggerType;
                                aPolicy.TriggerThreshold = policy.TriggerThreshold;
                                _DbContext.SaveChanges();

                                foreach (var itemOld in aPolicy.CrossRptPolicy)
                                {
                                    if (!policy.CrossRptPolicy.Any(w => w.CrossRptPolicyId == itemOld.CrossRptPolicyId))
                                    {
                                        _DbContext.CrossRptPolicy.Remove(itemOld);
                                    }
                                }
                                _DbContext.SaveChanges();

                                if (policy.CrossRptPolicy != null && policy.CrossRptPolicy.Count > 0)
                                {
                                    foreach (var crp in policy.CrossRptPolicy)
                                    {
                                        var crpPolicy = _DbContext.CrossRptPolicy.FirstOrDefault(a => a.CrossRptPolicyId == crp.CrossRptPolicyId);
                                        if (crpPolicy == null)
                                        {
                                            var crossRptPolicy = new CrossRptPolicy()
                                            {
                                                CrossRptPolicyId = 0,
                                                AlarmPolicyId = aPolicy.AlarmPolicyId,
                                                UserId = crp.UserId
                                            };
                                            _DbContext.CrossRptPolicy.Add(crossRptPolicy);
                                            _DbContext.SaveChanges();
                                        }
                                        else
                                        {
                                            crpPolicy.UserId = crp.UserId;
                                            _DbContext.SaveChanges();
                                        }
                                    }
                                }

                                foreach (var itemOld in aPolicy.HaltExecPolicy)
                                {
                                    if (!policy.HaltExecPolicy.Any(w => w.HaltExecPolicyId == itemOld.HaltExecPolicyId))
                                    {
                                        _DbContext.HaltExecPolicy.Remove(itemOld);
                                    }
                                }
                                _DbContext.SaveChanges();

                                if (policy.HaltExecPolicy != null && policy.HaltExecPolicy.Count > 0)
                                {
                                    foreach (var hep in policy.HaltExecPolicy)
                                    {
                                        var hepPolicy = _DbContext.HaltExecPolicy.FirstOrDefault(a => a.HaltExecPolicyId == hep.HaltExecPolicyId);
                                        if (hepPolicy == null)
                                        {
                                            var haltExecPolicy = new HaltExecPolicy()
                                            {
                                                HaltExecPolicyId = 0,
                                                AlarmPolicyId = aPolicy.AlarmPolicyId,
                                                TagId = hep.TagId,
                                                TagValue = hep.TagValue
                                            };
                                            _DbContext.HaltExecPolicy.Add(haltExecPolicy);
                                            _DbContext.SaveChanges();
                                        }
                                        else
                                        {
                                            hepPolicy.TagId = hep.TagId;
                                            hepPolicy.TagValue = hep.TagValue;
                                            _DbContext.SaveChanges();
                                        }
                                    }
                                }
                            }
                        }
                    }

                    foreach (var itemOld in alarm.AlarmMsgHandler)
                    {
                        if (!entity.AlarmMsgHandler.Any(w => w.AlarmMsgHandlerId == itemOld.AlarmMsgHandlerId))
                        {
                            _DbContext.AlarmMsgToUser.RemoveRange(_DbContext.AlarmMsgToUser.Where(a => a.AlarmMsgHandlerId == itemOld.AlarmMsgHandlerId));
                            _DbContext.AlarmMsgHandler.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.AlarmMsgHandler != null && entity.AlarmMsgHandler.Count > 0)
                    {
                        foreach (var handler in entity.AlarmMsgHandler)
                        {
                            var aHandler = alarm.AlarmMsgHandler.FirstOrDefault(a => a.AlarmMsgHandlerId == handler.AlarmMsgHandlerId);
                            if (aHandler == null)
                            {
                                var alarmMsgHandler = new AlarmMsgHandler()
                                {
                                    AlarmMsgHandlerId = 0,
                                    AlarmId = alarm.AlarmId,
                                    MsgBizTypeId = handler.MsgBizTypeId,
                                    MsgType = handler.MsgType,
                                    MsgGrade = handler.MsgGrade,
                                    MsgTitleFormat = handler.MsgTitleFormat,
                                    MsgContentFormat = handler.MsgContentFormat,
                                };
                                _DbContext.AlarmMsgHandler.Add(alarmMsgHandler);
                                _DbContext.SaveChanges();

                                if (handler.AlarmMsgToUser != null && handler.AlarmMsgToUser.Count > 0)
                                {
                                    foreach (var user in handler.AlarmMsgToUser)
                                    {
                                        var alarmMsgToUser = new AlarmMsgToUser()
                                        {
                                            Id = 0,
                                            AlarmMsgHandlerId = alarmMsgHandler.AlarmMsgHandlerId,
                                            UserId = user.UserId
                                        };
                                        _DbContext.AlarmMsgToUser.Add(alarmMsgToUser);
                                        _DbContext.SaveChanges();
                                    }
                                }
                            }
                            else
                            {
                                aHandler.AlarmMsgToUser = _DbContext.AlarmMsgToUser.Where(a => a.AlarmMsgHandlerId == handler.AlarmMsgHandlerId).ToList();

                                aHandler.MsgBizTypeId = handler.MsgBizTypeId;
                                aHandler.MsgType = handler.MsgType;
                                aHandler.MsgGrade = handler.MsgGrade;
                                aHandler.MsgTitleFormat = handler.MsgTitleFormat;
                                aHandler.MsgContentFormat = handler.MsgContentFormat;
                                _DbContext.SaveChanges();

                                foreach (var itemOld in aHandler.AlarmMsgToUser)
                                {
                                    if (!handler.AlarmMsgToUser.Any(a => a.Id == itemOld.Id))
                                    {
                                        _DbContext.AlarmMsgToUser.Remove(itemOld);
                                    }
                                }
                                _DbContext.SaveChanges();

                                if (handler.AlarmMsgToUser != null && handler.AlarmMsgToUser.Count > 0)
                                {
                                    foreach (var user in handler.AlarmMsgToUser)
                                    {
                                        var msgToUser = _DbContext.AlarmMsgToUser.FirstOrDefault(a => a.Id == user.Id);
                                        if (msgToUser == null)
                                        {
                                            var alarmMsgToUser = new AlarmMsgToUser()
                                            {
                                                Id = 0,
                                                AlarmMsgHandlerId = aHandler.AlarmMsgHandlerId,
                                                UserId = user.UserId
                                            };
                                            _DbContext.AlarmMsgToUser.Add(alarmMsgToUser);
                                            _DbContext.SaveChanges();
                                        }
                                        else
                                        {
                                            msgToUser.UserId = user.UserId;
                                            _DbContext.SaveChanges();
                                        }
                                    }
                                }
                            }
                        }
                    }

                    foreach (var itemOld in alarm.AlarmIoHandler)
                    {
                        if (!entity.AlarmIoHandler.Any(w => w.AlarmIoHandlerId == itemOld.AlarmIoHandlerId))
                        {
                            _DbContext.AlarmIoHandler.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.AlarmIoHandler != null && entity.AlarmIoHandler.Count > 0)
                    {
                        foreach (var handler in entity.AlarmIoHandler)
                        {
                            var aHandler = alarm.AlarmIoHandler.FirstOrDefault(a => a.AlarmIoHandlerId == handler.AlarmIoHandlerId);
                            if (aHandler == null)
                            {
                                var alarmIoHandler = new AlarmIoHandler()
                                {
                                    AlarmIoHandlerId = 0,
                                    AlarmId = alarm.AlarmId,
                                    TagId = handler.TagId,
                                    TagValue = handler.TagValue
                                };
                                _DbContext.AlarmIoHandler.Add(alarmIoHandler);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                aHandler.TagId = handler.TagId;
                                aHandler.TagValue = handler.TagValue;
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

        public void DeleteAlarmById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var alarm = _DbContext.Alarm.Find(id);
                    _DbContext.ParamAlarmSetting.RemoveRange(_DbContext.ParamAlarmSetting.Where(m => m.AlarmSourceId == alarm.AlarmSourceId));
                    _DbContext.SaveChanges();
                    _DbContext.AndonAlarmSetting.RemoveRange(_DbContext.AndonAlarmSetting.Where(m => m.AlarmSourceId == alarm.AlarmSourceId));
                    _DbContext.SaveChanges();

                    var policies = _DbContext.AlarmPolicy.Where(m => m.AlarmId == id).ToList();
                    foreach (var policy in policies)
                    {
                        _DbContext.CrossRptPolicy.RemoveRange(_DbContext.CrossRptPolicy.Where(m => m.AlarmPolicyId == policy.AlarmPolicyId));
                        _DbContext.SaveChanges();
                        _DbContext.HaltExecPolicy.RemoveRange(_DbContext.HaltExecPolicy.Where(m => m.AlarmPolicyId == policy.AlarmPolicyId));
                        _DbContext.SaveChanges();
                    }
                    _DbContext.AlarmPolicy.RemoveRange(policies);
                    _DbContext.SaveChanges();

                    _DbContext.AlarmIoHandler.RemoveRange(_DbContext.AlarmIoHandler.Where(m => m.AlarmId == id));
                    _DbContext.SaveChanges();

                    var msgHandlers = _DbContext.AlarmMsgHandler.Where(m => m.AlarmId == id).ToList();
                    foreach (var msgHandler in msgHandlers)
                    {
                        _DbContext.AlarmMsgToUser.RemoveRange(_DbContext.AlarmMsgToUser.Where(m => m.AlarmMsgHandlerId == msgHandler.AlarmMsgHandlerId));
                        _DbContext.SaveChanges();
                    }
                    _DbContext.AlarmMsgHandler.RemoveRange(msgHandlers);
                    _DbContext.SaveChanges();

                    _DbContext.Alarm.Remove(alarm);
                    _DbContext.SaveChanges();
                    _DbContext.AlarmSource.Remove(_DbContext.AlarmSource.Find(alarm.AlarmSourceId));
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public AlarmDto GetAlarmById(int id)
        {
            try
            {
                var query = from a in _DbContext.Alarm.AsNoTracking()
                            join b in _DbContext.AlarmSource.AsNoTracking() on a.AlarmSourceId equals b.AlarmSourceId
                            where a.AlarmId == id
                            select new AlarmDto()
                            {
                                AlarmId = a.AlarmId,
                                AlarmSourceId = a.AlarmSourceId,
                                AlarmSourceType = b.AlarmSourceType,
                                AlarmSourceName = b.AlarmSourceName,
                                AlarmType = a.AlarmType,
                                Memo = b.Memo,
                                AlarmPolicy = (from aa in _DbContext.AlarmPolicy.AsNoTracking()
                                               where aa.AlarmId == a.AlarmId
                                               select new AlarmPolicyDto
                                               {
                                                   AlarmPolicyId = aa.AlarmPolicyId,
                                                   AlarmId = aa.AlarmId,
                                                   TriggerType = aa.TriggerType,
                                                   TriggerThreshold = aa.TriggerThreshold,
                                                   CrossRptPolicy = (from aaa in _DbContext.CrossRptPolicy.AsNoTracking()
                                                                     join aab in _DbContext.User.AsNoTracking() on aaa.UserId equals aab.UserId
                                                                     where aaa.AlarmPolicyId == aa.AlarmPolicyId
                                                                     select new CrossRptPolicyDto
                                                                     {
                                                                         CrossRptPolicyId = aaa.CrossRptPolicyId,
                                                                         AlarmPolicyId = aaa.AlarmPolicyId,
                                                                         UserId = aaa.UserId,
                                                                         UserCode = aab.UserCode,
                                                                         UserName = aab.UserName
                                                                     }).ToList(),
                                                   HaltExecPolicy = (from baa in _DbContext.HaltExecPolicy.AsNoTracking()
                                                                     join bab in _DbContext.Tag.AsNoTracking() on baa.TagId equals bab.TagId
                                                                     join bac in _DbContext.Device.AsNoTracking() on bab.DeviceId equals bac.DeviceId
                                                                     join bad in _DbContext.Channel.AsNoTracking() on bac.ChannelId equals bad.ChannelId
                                                                     where baa.AlarmPolicyId == aa.AlarmPolicyId
                                                                     select new HaltExecPolicyDto
                                                                     {
                                                                         HaltExecPolicyId = baa.HaltExecPolicyId,
                                                                         AlarmPolicyId = baa.AlarmPolicyId,
                                                                         TagId = baa.TagId,
                                                                         TagValue = baa.TagValue,
                                                                         TagFullName = bad.ChannelName + "." + bac.DeviceName + "." + bab.TagName
                                                                     }).ToList()
                                               }).ToList(),
                                AlarmIoHandler = (from baa in _DbContext.AlarmIoHandler.AsNoTracking()
                                                  join bab in _DbContext.Tag.AsNoTracking() on baa.TagId equals bab.TagId
                                                  join bac in _DbContext.Device.AsNoTracking() on bab.DeviceId equals bac.DeviceId
                                                  join bad in _DbContext.Channel.AsNoTracking() on bac.ChannelId equals bad.ChannelId
                                                  where baa.AlarmId == a.AlarmId
                                                  select new AlarmIoHandlerDto
                                                  {
                                                      AlarmIoHandlerId = baa.AlarmIoHandlerId,
                                                      AlarmId = baa.AlarmId,
                                                      TagId = baa.TagId,
                                                      TagValue = baa.TagValue,
                                                      TagFullName = bad.ChannelName + "." + bac.DeviceName + "." + bab.TagName
                                                  }).ToList(),
                                AlarmMsgHandler = (from bba in _DbContext.AlarmMsgHandler.AsNoTracking()
                                                   join bbb in _DbContext.MsgBizType.AsNoTracking() on bba.MsgBizTypeId equals bbb.MsgBizTypeId into bbbTemp
                                                   from bbbs in bbbTemp.DefaultIfEmpty()
                                                   where bba.AlarmId == a.AlarmId
                                                   select new AlarmMsgHandlerDto
                                                   {
                                                       AlarmMsgHandlerId = bba.AlarmMsgHandlerId,
                                                       AlarmId = bba.AlarmId,
                                                       MsgBizTypeId = bba.MsgBizTypeId,
                                                       MsgBizTypeName = bbbs.MsgBizTypeName,
                                                       MsgType = bba.MsgType,
                                                       MsgGrade = bba.MsgGrade,
                                                       MsgTitleFormat = bba.MsgTitleFormat,
                                                       MsgContentFormat = bba.MsgContentFormat,
                                                       AlarmMsgToUser = (from bbaa in _DbContext.AlarmMsgToUser.AsNoTracking()
                                                                         join bbab in _DbContext.User.AsNoTracking() on bbaa.UserId equals bbab.UserId
                                                                         where bbaa.AlarmMsgHandlerId == bba.AlarmMsgHandlerId
                                                                         select new AlarmMsgToUserDto
                                                                         {
                                                                             Id = bbaa.Id,
                                                                             AlarmMsgHandlerId = bbaa.AlarmMsgHandlerId,
                                                                             UserId = bbaa.UserId,
                                                                             UserCode = bbab.UserCode,
                                                                             UserName = bbab.UserName
                                                                         }).ToList()
                                                   }).ToList(),
                                ParamAlarmSetting = (from ca in _DbContext.ParamAlarmSetting.AsNoTracking()
                                                     join cb in _DbContext.Param.AsNoTracking() on ca.ParamId equals cb.ParamId
                                                     where ca.AlarmSourceId == a.AlarmSourceId
                                                     select new ParamAlarmSettingDto
                                                     {
                                                         ParamAlarmSettingId = ca.ParamAlarmSettingId,
                                                         ParamSource = ca.ParamSource,
                                                         ParamSourceId = ca.ParamSourceId,
                                                         ParamSourceName = ca.ParamSource == 1010 ? _DbContext.Eq.FirstOrDefault(x => x.EqId == ca.ParamSourceId).EqName : "",
                                                         ParamId = ca.ParamId,
                                                         ParamName = cb.ParamName,
                                                         CompareMethod = ca.CompareMethod,
                                                         Threshold = ca.Threshold
                                                     }).FirstOrDefault(),
                                AndonAlarmSetting = (from da in _DbContext.AndonAlarmSetting.AsNoTracking()
                                                     join db in _DbContext.Param.AsNoTracking() on da.ParamId equals db.ParamId
                                                     join dc in _DbContext.AndonType.AsNoTracking() on da.AndonTypeId equals dc.AndonTypeId
                                                     where da.AlarmSourceId == a.AlarmSourceId
                                                     select new AndonAlarmSettingDto
                                                     {
                                                         AndonAlarmSettingId = da.AndonAlarmSettingId,
                                                         ParamSource = da.ParamSource,
                                                         ParamSourceId = da.ParamSourceId,
                                                         ParamSourceName = da.ParamSource == 1010 ? _DbContext.Eq.FirstOrDefault(x => x.EqId == da.ParamSourceId).EqName : "",
                                                         ParamId = da.ParamId,
                                                         ParamName = db.ParamName,
                                                         CompareMethod = da.CompareMethod,
                                                         Threshold = da.Threshold,
                                                         AndonTypeId = da.AndonTypeId,
                                                         AndonTypeName = dc.AndonTypeName,
                                                     }).FirstOrDefault(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("未查询到相关记录");
                }

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ParamAlarmSettingDto> GetParamAlarmSettingList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Alarm.AsNoTracking()
                            join b in _DbContext.AlarmSource.AsNoTracking() on a.AlarmSourceId equals b.AlarmSourceId
                            join c in _DbContext.ParamAlarmSetting.AsNoTracking() on b.AlarmSourceId equals c.AlarmSourceId
                            select new ParamAlarmSettingDto
                            {
                                AlarmId = a.AlarmId,
                                AlarmSourceId = a.AlarmSourceId,
                                AlarmSourceType = b.AlarmSourceType,
                                AlarmSourceName = (c.ParamSource == 1010 ? "设备 - " + (_DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).EqName : "")
                                : c.ParamSource == 1020 ? "仪表 - " + (_DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).MeterName : "") : "")
                                + " - " + (_DbContext.Param.Any(x => x.ParamId == c.ParamId) ? _DbContext.Param.First(x => x.ParamId == c.ParamId).ParamName : ""),
                                AlarmType = a.AlarmType,
                                Memo = b.Memo,
                                ParamAlarmSettingId = c.ParamAlarmSettingId,
                                ParamSource = c.ParamSource,
                                ParamSourceId = c.ParamSourceId,
                                ParamDigitalEntityId = c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).DigitalEntityId : 0 : 0,
                                ParamSourceName = c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).EqName : "" : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).MeterName : "" : "",
                                ParamId = c.ParamId,
                                ParamName = _DbContext.Param.Any(x => x.ParamId == c.ParamId) ? _DbContext.Param.First(x => x.ParamId == c.ParamId).ParamName : "",
                                CompareMethod = c.CompareMethod,
                                Threshold = c.Threshold
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<AndonAlarmSettingDto> GetAndonAlarmSettingList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Alarm.AsNoTracking()
                            join b in _DbContext.AlarmSource.AsNoTracking() on a.AlarmSourceId equals b.AlarmSourceId
                            join c in _DbContext.AndonAlarmSetting.AsNoTracking() on b.AlarmSourceId equals c.AlarmSourceId
                            join d in _DbContext.AndonType.AsNoTracking() on c.AndonTypeId equals d.AndonTypeId
                            select new AndonAlarmSettingDto()
                            {
                                AlarmId = a.AlarmId,
                                AlarmSourceId = a.AlarmSourceId,
                                AlarmSourceType = b.AlarmSourceType,
                                AlarmSourceName = (c.ParamSource == 1010 ? "设备 - " + (_DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).EqName : "")
                                : c.ParamSource == 1020 ? "仪表 - " + (_DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).MeterName : "") : "")
                                + " - " + (_DbContext.Param.Any(x => x.ParamId == c.ParamId) ? _DbContext.Param.First(x => x.ParamId == c.ParamId).ParamName : ""),
                                AlarmType = a.AlarmType,
                                Memo = b.Memo,
                                AndonAlarmSettingId = c.AndonAlarmSettingId,
                                ParamSource = c.ParamSource,
                                ParamSourceId = c.ParamSourceId,
                                ParamDigitalEntityId = c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).DigitalEntityId : 0 : 0,
                                ParamSourceName = c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).EqName : "" : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).MeterName : "" : "",
                                ParamId = c.ParamId,
                                ParamName = _DbContext.Param.Any(x => x.ParamId == c.ParamId) ? _DbContext.Param.First(x => x.ParamId == c.ParamId).ParamName : "",
                                CompareMethod = c.CompareMethod,
                                Threshold = c.Threshold,
                                AndonTypeId = c.AndonTypeId,
                                AndonTypeName = d.AndonTypeName
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<AlarmStatusDto> GetNewestAlarmStatusList(QueryCondition queryCondition)
        {
            try
            {
                //var alarmList = (from a in _DbContext.Alarm.AsNoTracking()
                //                 select new AlarmStatusDto()
                //                 {
                //                     AlarmId = a.AlarmId,
                //                     AlarmType = a.AlarmType,
                //                     AlarmValue = 0
                //                 }).ToList();

                ////var newestAlarmStatusList = (from row in _DbContext.ts_alarm
                ////                             group row by row.alarmid into g
                ////                             select new
                ////                             {
                ////                                 AlarmId = g.Key,
                ////                                 AlarmValue = g.OrderByDescending(m => m.timestamp).First().alarmvalue,
                ////                                 AlarmDateTime = g.OrderByDescending(m => m.timestamp).First().timestamp
                ////                             }).ToList();

                ////var query = from a in alarmList
                ////            join b in newestAlarmStatusList on a.AlarmId equals b.AlarmId into bTemp
                ////            from bb in bTemp.DefaultIfEmpty()
                ////            select new AlarmStatusDto()
                ////            {
                ////                AlarmId = a.AlarmId,
                ////                AlarmType = a.AlarmType,
                ////                AlarmValue = bb == null ? a.AlarmValue : bb.AlarmValue,
                ////                AlarmDateTime = bb == null ? DateTime.MinValue : bb.AlarmDateTime
                ////            };

                //return query.AsQueryable().ToQueryResultByCondition(queryCondition);

                throw new NotImplementedException();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<AndonTypeDto> GetAndonTypeList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.AndonType.AsNoTracking()
                            select new AndonTypeDto
                            {
                                AndonTypeId = a.AndonTypeId,
                                AndonTypeCode = a.AndonTypeCode,
                                AndonTypeName = a.AndonTypeName,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void TurnOffAndon(int alarmId)
        {
            try
            {
                var query = from a in _DbContext.Alarm.AsNoTracking()
                            join b in _DbContext.AlarmSource.AsNoTracking() on a.AlarmSourceId equals b.AlarmSourceId
                            join c in _DbContext.AndonAlarmSetting.AsNoTracking() on b.AlarmSourceId equals c.AlarmSourceId
                            join d in _DbContext.AndonType.AsNoTracking() on c.AndonTypeId equals d.AndonTypeId
                            where a.AlarmId == alarmId
                            select new AndonAlarmSettingDto()
                            {
                                AlarmId = a.AlarmId,
                                AlarmSourceId = a.AlarmSourceId,
                                AlarmSourceType = b.AlarmSourceType,
                                AlarmSourceName = (c.ParamSource == 1010 ? "设备 - " + (_DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).EqName : "")
                                : c.ParamSource == 1020 ? "仪表 - " + (_DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).MeterName : "") : "")
                                + " - " + (_DbContext.Param.Any(x => x.ParamId == c.ParamId) ? _DbContext.Param.First(x => x.ParamId == c.ParamId).ParamName : ""),
                                AlarmType = a.AlarmType,
                                Memo = b.Memo,
                                AndonAlarmSettingId = c.AndonAlarmSettingId,
                                ParamSource = c.ParamSource,
                                ParamSourceId = c.ParamSourceId,
                                ParamDigitalEntityId = c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).DigitalEntityId : 0 : 0,
                                ParamSourceName = c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).EqName : "" : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).MeterName : "" : "",
                                ParamId = c.ParamId,
                                ParamName = _DbContext.Param.Any(x => x.ParamId == c.ParamId) ? _DbContext.Param.First(x => x.ParamId == c.ParamId).ParamName : "",
                                CompareMethod = c.CompareMethod,
                                Threshold = c.Threshold,
                                AndonTypeId = c.AndonTypeId,
                                AndonTypeName = d.AndonTypeName,
                                TagId = _DbContext.DigitalEntityParamItem.Any(m => m.ParamId == c.ParamId && m.DigitalEntityId == (c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).DigitalEntityId : 0 : 0))
                                           ? _DbContext.DigitalEntityParamItem.First(m => m.ParamId == c.ParamId && m.DigitalEntityId == (c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).DigitalEntityId : 0 : 0)).TagId
                                           : 0
                            };

                var andon = query.FirstOrDefault();
                if (andon == null)
                    throw new BusinessException("未设置安灯");

                var tag = _DbContext.Tag.Find(andon.TagId);
                if (tag == null)
                    throw new BusinessException("未绑定通讯点位");

                if (tag.TagType != (int)TagType.User)
                    throw new BusinessException("通讯点位选择错误，请选择用户点位");

                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void TurnOnAndon(int alarmId)
        {
            try
            {
                var query = from a in _DbContext.Alarm.AsNoTracking()
                            join b in _DbContext.AlarmSource.AsNoTracking() on a.AlarmSourceId equals b.AlarmSourceId
                            join c in _DbContext.AndonAlarmSetting.AsNoTracking() on b.AlarmSourceId equals c.AlarmSourceId
                            join d in _DbContext.AndonType.AsNoTracking() on c.AndonTypeId equals d.AndonTypeId
                            where a.AlarmId == alarmId
                            select new AndonAlarmSettingDto()
                            {
                                AlarmId = a.AlarmId,
                                AlarmSourceId = a.AlarmSourceId,
                                AlarmSourceType = b.AlarmSourceType,
                                AlarmSourceName = (c.ParamSource == 1010 ? "设备 - " + (_DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).EqName : "")
                                : c.ParamSource == 1020 ? "仪表- " + (_DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).MeterName : "") : "")
                                + " - " + (_DbContext.Param.Any(x => x.ParamId == c.ParamId) ? _DbContext.Param.First(x => x.ParamId == c.ParamId).ParamName : ""),
                                AlarmType = a.AlarmType,
                                Memo = b.Memo,
                                AndonAlarmSettingId = c.AndonAlarmSettingId,
                                ParamSource = c.ParamSource,
                                ParamSourceId = c.ParamSourceId,
                                ParamDigitalEntityId = c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).DigitalEntityId : 0 : 0,
                                ParamSourceName = c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).EqName : "" : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).MeterName : "" : "",
                                ParamId = c.ParamId,
                                ParamName = _DbContext.Param.Any(x => x.ParamId == c.ParamId) ? _DbContext.Param.First(x => x.ParamId == c.ParamId).ParamName : "",
                                CompareMethod = c.CompareMethod,
                                Threshold = c.Threshold,
                                AndonTypeId = c.AndonTypeId,
                                AndonTypeName = d.AndonTypeName,
                                TagId = _DbContext.DigitalEntityParamItem.Any(m => m.ParamId == c.ParamId && m.DigitalEntityId == (c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).DigitalEntityId : 0 : 0))
                                           ? _DbContext.DigitalEntityParamItem.First(m => m.ParamId == c.ParamId && m.DigitalEntityId == (c.ParamSource == 1010 ? _DbContext.Eq.Any(x => x.EqId == c.ParamSourceId) ? _DbContext.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? _DbContext.Meter.Any(x => x.MeterId == c.ParamSourceId) ? _DbContext.Meter.First(x => x.MeterId == c.ParamSourceId).DigitalEntityId : 0 : 0)).TagId
                                           : 0
                            };

                var andon = query.FirstOrDefault();
                if (andon == null)
                    throw new BusinessException("未设置安灯");

                var tag = _DbContext.Tag.Find(andon.TagId);
                if (tag == null)
                    throw new BusinessException("未绑定通讯点位");

                if (tag.TagType != (int)TagType.User)
                    throw new BusinessException("通讯点位选择错误，请选择用户点位");

                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}

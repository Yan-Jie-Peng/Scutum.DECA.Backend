using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Scutum.Data.Dtos;
using Scutum.Data.Models;

namespace Scutum.Alarming;

/// <summary>
/// 报警监督器：加载报警配置、在循环中守护数据处理与提交线程；配置变更时可重建内存态（对齐 IIoT <see cref="Scutum.IIoT.DataSupervisor"/> 职责划分）。
/// </summary>
public class AlarmSupervisor
{
    private readonly IDbContextFactory<ScutumContext> _dbContextFactory;

    private Task? _task;
    private volatile bool _isInit;
    private volatile bool _isRunning;
    private DateTime _startDateTime = DateTime.MinValue;
    private int _interval = 10000;

    public AlarmSupervisor(IDbContextFactory<ScutumContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public bool IsRunning => _isRunning;
    public DateTime StartDateTime { get => _startDateTime; set => _startDateTime = value; }
    public int Interval { get => _interval; set => _interval = value; }

    /// <summary>
    /// 启动监督循环（初始化在首次 DoWork 中完成，便于与 IIoT 一样支持「停处理器→刷队列→重建」）。
    /// </summary>
    public void Startup()
    {
        try
        {
            _isRunning = true;
            StartDateTime = DateTime.Now;
            _task = new Task(DoWork);
            _task.Start();
            AlarmLogger.Logger.Info("【AlarmSupervisor】Start");
        }
        catch (Exception ex)
        {
            Shutdown();
            AlarmLogger.Logger.Error($"【AlarmSupervisor】Start Exception: {ex.Message}");
        }
    }

    /// <summary>
    /// 停止监督循环并停机处理器、提交器。
    /// </summary>
    public void Shutdown()
    {
        try
        {
            _isRunning = false;
            AlarmProcessor.Instance.Shutdown();
            AlarmMsgCommitter.Instance.Shutdown();
            _isInit = false;
            Thread.Sleep(20);
            AlarmLogger.Logger.Info("【AlarmSupervisor】Stop.");
        }
        catch (Exception ex)
        {
            AlarmLogger.Logger.Error($"【AlarmSupervisor】Stop Exception: {ex.Message}");
        }
    }

    private void DoWork()
    {
        while (_isRunning)
        {
            Thread.Sleep(_interval);
            try
            {
                if (!_isInit)
                    ReinitializeServices();

                GuardDataServices();
            }
            catch (Exception ex)
            {
                AlarmLogger.Logger.Error($"【AlarmSupervisor】Unknown Exception: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// 完整重建报警内存态（后续可改为「配置版本号变更时再调用」）。
    /// </summary>
    private void ReinitializeServices()
    {
        AlarmProcessor.Instance.Shutdown();
        AlarmMsgCommitter.Instance.Shutdown();
        AlarmMsgCommitter.Instance.FlushPendingAlarmsBeforeClear();

        lock (AlarmDataPool.LockObject)
        {
            Initialize();
        }
    }

    private void Initialize()
    {
        try
        {
            AlarmDataPool.Instance.Clear();
            LoadAlarmSettingsAndSnapshots();
            _isInit = true;
            AlarmLogger.Logger.Info("【AlarmSupervisor】Initialize Successful");
        }
        catch (Exception ex)
        {
            _isInit = false;
            AlarmLogger.Logger.Error($"【AlarmSupervisor】Initialize Exception: {ex.Message}");
        }
    }

    /// <summary>
    /// 从库中加载报警设定，并初始化 <see cref="AlarmDataPool.NewestAlarmList"/> 快照（判定逻辑在 <see cref="AlarmProcessor"/> 中细化）。
    /// </summary>
    private void LoadAlarmSettingsAndSnapshots()
    {
        using var db = _dbContextFactory.CreateDbContext();

        AlarmDataPool.Instance.AlarmSettingList.Clear();
        AlarmDataPool.Instance.NewestAlarmList.Clear();
        var andonAlarmSetting = from a in db.Alarm.AsNoTracking()
                                join b in db.AlarmSource.AsNoTracking() on a.AlarmSourceId equals b.AlarmSourceId
                                join c in db.AndonAlarmSetting.AsNoTracking() on b.AlarmSourceId equals c.AlarmSourceId
                                select new AlarmSettingDto()
                                {
                                    AlarmId = a.AlarmId,
                                    CompareMethod = c.CompareMethod,
                                    Threshold = c.Threshold,
                                    TagId = db.DigitalEntityParamItem.Any(m => m.ParamId == c.ParamId && m.DigitalEntityId == (c.ParamSource == 1010 ? db.Eq.Any(x => x.EqId == c.ParamSourceId) ? db.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? 0 : 0))
                                               ? db.DigitalEntityParamItem.First(m => m.ParamId == c.ParamId && m.DigitalEntityId == (c.ParamSource == 1010 ? db.Eq.Any(x => x.EqId == c.ParamSourceId) ? db.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? 0 : 0)).TagId
                                               : 0,
                                    AlarmIoHandler = (from baa in db.AlarmIoHandler.AsNoTracking()
                                                      join bab in db.Tag.AsNoTracking() on baa.TagId equals bab.TagId
                                                      join bac in db.Device.AsNoTracking() on bab.DeviceId equals bac.DeviceId
                                                      join bad in db.Channel.AsNoTracking() on bac.ChannelId equals bad.ChannelId
                                                      where baa.AlarmId == a.AlarmId
                                                      select new AlarmIoHandlerDto
                                                      {
                                                          AlarmIoHandlerId = baa.AlarmIoHandlerId,
                                                          AlarmId = baa.AlarmId,
                                                          TagId = baa.TagId,
                                                          TagValue = baa.TagValue,
                                                          TagFullName = bad.ChannelName + "." + bac.DeviceName + "." + bab.TagName
                                                      }).ToList(),
                                    AlarmMsgHandler = (from bba in db.AlarmMsgHandler.AsNoTracking()
                                                       join bbb in db.MsgBizType.AsNoTracking() on bba.MsgBizTypeId equals bbb.MsgBizTypeId into bbbTemp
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
                                                           AlarmMsgToUser = (from bbaa in db.AlarmMsgToUser.AsNoTracking()
                                                                             join bbab in db.User.AsNoTracking() on bbaa.UserId equals bbab.UserId
                                                                             where bbaa.AlarmMsgHandlerId == bba.AlarmMsgHandlerId
                                                                             select new AlarmMsgToUserDto
                                                                             {
                                                                                 Id = bbaa.Id,
                                                                                 AlarmMsgHandlerId = bbaa.AlarmMsgHandlerId,
                                                                                 UserId = bbaa.UserId,
                                                                                 UserCode = bbab.UserCode,
                                                                                 UserName = bbab.UserName
                                                                             }).ToList()
                                                       }).ToList()
                                };
        AlarmDataPool.Instance.AlarmSettingList.AddRange(andonAlarmSetting.ToList());
        var paramAlarmSetting = from a in db.Alarm.AsNoTracking()
                    join b in db.AlarmSource.AsNoTracking() on a.AlarmSourceId equals b.AlarmSourceId
                    join c in db.ParamAlarmSetting.AsNoTracking() on b.AlarmSourceId equals c.AlarmSourceId
                    select new AlarmSettingDto
                    {
                        AlarmId = a.AlarmId,
                        CompareMethod = c.CompareMethod,
                        Threshold = c.Threshold,
                        TagId = db.DigitalEntityParamItem.Any(m => m.ParamId == c.ParamId && m.DigitalEntityId == (c.ParamSource == 1010 ? db.Eq.Any(x => x.EqId == c.ParamSourceId) ? db.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? 0 : 0))
                                               ? db.DigitalEntityParamItem.First(m => m.ParamId == c.ParamId && m.DigitalEntityId == (c.ParamSource == 1010 ? db.Eq.Any(x => x.EqId == c.ParamSourceId) ? db.Eq.First(x => x.EqId == c.ParamSourceId).DigitalEntityId : 0 : c.ParamSource == 1020 ? 0 : 0)).TagId
                                               : 0,
                        AlarmIoHandler = (from baa in db.AlarmIoHandler.AsNoTracking()
                                          join bab in db.Tag.AsNoTracking() on baa.TagId equals bab.TagId
                                          join bac in db.Device.AsNoTracking() on bab.DeviceId equals bac.DeviceId
                                          join bad in db.Channel.AsNoTracking() on bac.ChannelId equals bad.ChannelId
                                          where baa.AlarmId == a.AlarmId
                                          select new AlarmIoHandlerDto
                                          {
                                              AlarmIoHandlerId = baa.AlarmIoHandlerId,
                                              AlarmId = baa.AlarmId,
                                              TagId = baa.TagId,
                                              TagValue = baa.TagValue,
                                              TagFullName = bad.ChannelName + "." + bac.DeviceName + "." + bab.TagName
                                          }).ToList(),
                        AlarmMsgHandler = (from bba in db.AlarmMsgHandler.AsNoTracking()
                                           join bbb in db.MsgBizType.AsNoTracking() on bba.MsgBizTypeId equals bbb.MsgBizTypeId into bbbTemp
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
                                               AlarmMsgToUser = (from bbaa in db.AlarmMsgToUser.AsNoTracking()
                                                                 join bbab in db.User.AsNoTracking() on bbaa.UserId equals bbab.UserId
                                                                 where bbaa.AlarmMsgHandlerId == bba.AlarmMsgHandlerId
                                                                 select new AlarmMsgToUserDto
                                                                 {
                                                                     Id = bbaa.Id,
                                                                     AlarmMsgHandlerId = bbaa.AlarmMsgHandlerId,
                                                                     UserId = bbaa.UserId,
                                                                     UserCode = bbab.UserCode,
                                                                     UserName = bbab.UserName
                                                                 }).ToList()
                                           }).ToList()
                    };
        AlarmDataPool.Instance.AlarmSettingList.AddRange(paramAlarmSetting.ToList());

        //从数据库取出报警的当前状态值
        var newestAlarmStatusList = (from row in db.ts_alarm
                                     group row by row.alarmid into g
                                     select new
                                     {
                                         AlarmId = g.Key,
                                         AlarmOn = g.OrderByDescending(m => m.timestamp).First().alarmon,
                                         AlarmDateTime = g.OrderByDescending(m => m.timestamp).First().timestamp
                                     }).ToList();

        var query = from setting in AlarmDataPool.Instance.AlarmSettingList
                    join status in newestAlarmStatusList on setting.AlarmId equals status.AlarmId into statusTemp
                    from status in statusTemp.DefaultIfEmpty()
                    select new AlarmStatusDto()
                    {
                        AlarmId = setting.AlarmId,
                        AlarmOn = status == null ? false : status.AlarmOn,
                        AlarmDateTime = status == null ? DateTime.MinValue : status.AlarmDateTime
                    };
        AlarmDataPool.Instance.NewestAlarmList.AddRange(query.ToList());
    }

    private static void GuardDataServices()
    {
        if (!AlarmMsgCommitter.Instance.IsRunning)
            AlarmMsgCommitter.Instance.Startup();

        if (!AlarmProcessor.Instance.IsRunning)
            AlarmProcessor.Instance.Startup();
    }
}

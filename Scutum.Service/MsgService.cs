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

namespace Scutum.Service
{
    public class MsgService : IMsgService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;

        public MsgService(ScutumContext context, IOptions<AppSettingArgs> settings)
        {
            _DbContext = context;
            _Appsetting = settings;
        }

        public QueryResult<MsgBizTypeDto> GetMsgBizTypeList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.MsgBizType
                            select new MsgBizTypeDto()
                            {
                                MsgBizTypeId = a.MsgBizTypeId,
                                MsgBizTypeCode = a.MsgBizTypeCode,
                                MsgBizTypeName = a.MsgBizTypeName,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteMsg(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var msg = _DbContext.Msg.Find(id);
                    _DbContext.MsgDeleteRecord.Add(new MsgDeleteRecord()
                    {
                        MsgDeleteRecordId = 0,
                        MsgId = id,
                        DeleteUserId = userId,
                        DeleteDateTime = DateTime.Now
                    });
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void ForwardMsg(int msgId, int currentUserId, List<int> userIds)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var msg = _DbContext.Msg.Find(msgId);

                    var readModel = new MsgReadRecord()
                    {
                        MsgReadRecordId = 0,
                        MsgId = msg.MsgId,
                        ReadUserId = currentUserId,
                        ReadDateTime = DateTime.Now
                    };
                    _DbContext.MsgReadRecord.Add(readModel);
                    _DbContext.SaveChanges();

                    foreach (var useId in userIds)
                    {
                        _DbContext.MsgReceiveRecord.Add(new MsgReceiveRecord()
                        {
                            MsgReceiveRecordId = 0,
                            MsgId = msgId,
                            ReceiveUserId = useId,
                            ReceiveDateTime = DateTime.Now
                        });
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public MsgDto GetMsgById(int id)
        {
            try
            {
                var query = from a in _DbContext.Msg.Include(m => m.MsgBizType)
                            join b in _DbContext.User on a.SenderUserId equals b.UserId
                            where a.MsgId == id
                            select new MsgDto()
                            {
                                MsgId = a.MsgId,
                                MsgBizTypeId = a.MsgBizTypeId,
                                MsgBizTypeName = a.MsgBizType.MsgBizTypeName,
                                MsgRsType = a.MsgRsType,
                                MsgGrade = a.MsgGrade,
                                MsgType = a.MsgType,
                                MsgTitle = a.MsgTitle,
                                MsgContent = a.MsgContent,
                                SenderUserId = a.SenderUserId,
                                SenderUserName = b.UserName,
                                SenderDateTime = a.SenderDateTime
                            };
                return query.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ReceiveMsgDto> GetReceiveMsgList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.MsgReceiveRecord.Include(m => m.Msg).Include(m => m.Msg.MsgBizType)
                            join b in _DbContext.User on a.ReceiveUserId equals b.UserId
                            join c in _DbContext.User on a.Msg.SenderUserId equals c.UserId
                            select new ReceiveMsgDto()
                            {
                                MsgId = a.MsgId,
                                MsgBizTypeId = a.Msg.MsgBizTypeId,
                                MsgBizTypeName = a.Msg.MsgBizType.MsgBizTypeName,
                                MsgGrade = a.Msg.MsgGrade,
                                MsgRsType = a.Msg.MsgRsType,
                                MsgType = a.Msg.MsgType,
                                MsgTitle = a.Msg.MsgTitle,
                                MsgContent = a.Msg.MsgContent,
                                ReceiveUserId = a.ReceiveUserId,
                                ReceiveUserName = b.UserName,
                                ReceiveDateTime = a.ReceiveDateTime,
                                HasDelete = _DbContext.MsgDeleteRecord.Any(m => m.MsgId == a.MsgId && m.DeleteUserId == a.ReceiveUserId) ? true : false,
                                HasRead = _DbContext.MsgReadRecord.Any(m => m.MsgId == a.MsgId && m.ReadUserId == a.ReceiveUserId) ? true : false,
                                SenderUserId = a.Msg.SenderUserId,
                                SenderUserName = c.UserName,
                                SenderDateTime = a.Msg.SenderDateTime
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void ReplyMsg(MsgReplyRecordDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (entity == null || entity.OriginalMsgId == 0)
                    {
                        throw new BusinessException("参数错误");
                    }
                    var msg = _DbContext.Msg.Find(entity.OriginalMsgId);

                    var readModel = new MsgReadRecord()
                    {
                        MsgReadRecordId = 0,
                        MsgId = msg.MsgId,
                        ReadUserId = entity.ReplyUserId,
                        ReadDateTime = DateTime.Now
                    };
                    _DbContext.MsgReadRecord.Add(readModel);
                    _DbContext.SaveChanges();

                    var msgModel = new Msg()
                    {
                        MsgId = 0,
                        MsgBizTypeId = msg.MsgBizTypeId,
                        MsgGrade = msg.MsgGrade,
                        MsgRsType = msg.MsgRsType,
                        MsgType = msg.MsgType,
                        MsgTitle = entity.ReplyTitle,
                        MsgContent = entity.ReplyContent,
                        SenderUserId = entity.ReplyUserId,
                        SenderDateTime = DateTime.Now
                    };
                    _DbContext.Msg.Add(msgModel);
                    _DbContext.SaveChanges();

                    var receiveModel = new MsgReceiveRecord()
                    {
                        MsgReceiveRecordId = 0,
                        MsgId = msgModel.MsgId,
                        ReceiveUserId = msg.SenderUserId,
                        ReceiveDateTime = DateTime.Now
                    };
                    _DbContext.MsgReceiveRecord.Add(receiveModel);
                    _DbContext.SaveChanges();

                    var replyModel = new MsgReplyRecord()
                    {
                        MsgReplyRecordId = 0,
                        MsgId = msgModel.MsgId,
                        OriginalMsgId = msg.MsgId,
                        ReplyUserId = entity.ReplyUserId,
                        ReplyDateTime = DateTime.Now
                    };
                    _DbContext.MsgReplyRecord.Add(replyModel);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void ReadMsg(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var msg = _DbContext.Msg.Find(id);
                    if (msg == null)
                    {
                        throw new BusinessException("消息不存在");
                    }
                    var readModel = new MsgReadRecord()
                    {
                        MsgReadRecordId = 0,
                        MsgId = msg.MsgId,
                        ReadUserId = userId,
                        ReadDateTime = DateTime.Now
                    };
                    _DbContext.MsgReadRecord.Add(readModel);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void ReadMsgAll(int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var query = from a in _DbContext.MsgReceiveRecord.Include(m => m.Msg).Include(m => m.Msg.MsgBizType)
                                join b in _DbContext.User on a.ReceiveUserId equals b.UserId
                                join c in _DbContext.User on a.Msg.SenderUserId equals c.UserId
                                select new ReceiveMsgDto()
                                {
                                    MsgId = a.MsgId,
                                    MsgBizTypeId = a.Msg.MsgBizTypeId,
                                    MsgBizTypeName = a.Msg.MsgBizType.MsgBizTypeName,
                                    MsgGrade = a.Msg.MsgGrade,
                                    MsgRsType = a.Msg.MsgRsType,
                                    MsgType = a.Msg.MsgType,
                                    MsgTitle = a.Msg.MsgTitle,
                                    MsgContent = a.Msg.MsgContent,
                                    ReceiveUserId = a.ReceiveUserId,
                                    ReceiveUserName = b.UserName,
                                    ReceiveDateTime = a.ReceiveDateTime,
                                    HasDelete = _DbContext.MsgDeleteRecord.Any(m => m.MsgId == a.MsgId && m.DeleteUserId == a.ReceiveUserId) ? true : false,
                                    HasRead = _DbContext.MsgReadRecord.Any(m => m.MsgId == a.MsgId && m.ReadUserId == a.ReceiveUserId) ? true : false,
                                    SenderUserId = a.Msg.SenderUserId,
                                    SenderUserName = c.UserName,
                                    SenderDateTime = a.Msg.SenderDateTime
                                };
                    var list = query.Where(m => !m.HasDelete && !m.HasRead && m.ReceiveUserId == userId).ToList();
                    List<MsgReadRecord> msgReadRecords = new List<MsgReadRecord>();
                    foreach (var item in list)
                    {
                        msgReadRecords.Add(new MsgReadRecord()
                        {
                            MsgReadRecordId = 0,
                            MsgId = item.MsgId,
                            ReadUserId = userId,
                            ReadDateTime = DateTime.Now
                        });
                    }
                    _DbContext.MsgReadRecord.AddRange(msgReadRecords);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void ReadMsgBatch(List<int> ids, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var list = _DbContext.Msg.Where(m => ids.Contains(m.MsgId)).ToList();
                    List<MsgReadRecord> msgReadRecords = new List<MsgReadRecord>();
                    foreach (var item in list)
                    {
                        msgReadRecords.Add(new MsgReadRecord()
                        {
                            MsgReadRecordId = 0,
                            MsgId = item.MsgId,
                            ReadUserId = userId,
                            ReadDateTime = DateTime.Now
                        });
                    }
                    _DbContext.MsgReadRecord.AddRange(msgReadRecords);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteMsgBatch(List<int> ids, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var list = _DbContext.Msg.Where(m => ids.Contains(m.MsgId)).ToList();
                    List<MsgDeleteRecord> msgDeleteRecords = new List<MsgDeleteRecord>();
                    foreach (var item in list)
                    {
                        msgDeleteRecords.Add(new MsgDeleteRecord()
                        {
                            MsgDeleteRecordId = 0,
                            MsgId = item.MsgId,
                            DeleteUserId = userId,
                            DeleteDateTime = DateTime.Now
                        });
                    }
                    _DbContext.MsgDeleteRecord.AddRange(msgDeleteRecords);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}

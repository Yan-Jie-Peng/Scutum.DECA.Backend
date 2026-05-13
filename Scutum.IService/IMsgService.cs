using Scutum.Core;
using System.Collections.Generic;

namespace Scutum.IService
{
    /// <summary>
    /// Msg服务
    /// </summary>
    public interface IMsgService
    {
        QueryResult<Data.Dtos.MsgBizTypeDto> GetMsgBizTypeList(QueryCondition queryCondition);

        QueryResult<Data.Dtos.ReceiveMsgDto> GetReceiveMsgList(QueryCondition queryCondition);

        void ReplyMsg(Data.Dtos.MsgReplyRecordDto entity);

        void ForwardMsg(int msgId, int currentUserId, List<int> userIds);

        void DeleteMsg(int id, int userId);

        Data.Dtos.MsgDto GetMsgById(int id);

        void ReadMsg(int id, int userId);

        void ReadMsgAll(int userId);

        void ReadMsgBatch(List<int> ids, int userId);

        void DeleteMsgBatch(List<int> ids, int userId);
    }
}

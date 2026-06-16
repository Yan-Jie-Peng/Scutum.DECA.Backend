using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// ��Ϣ
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Msg")]
    public class MsgController : ControllerBase
    {
        private readonly IMsgService _Service;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="service"></param>
        public MsgController(IMsgService service)
        {
            _Service = service;
        }

        /// <summary>
        /// ������ѯ
        /// </summary>
        /// <param name="queryCondition">���ˡ����򡢷�ҳ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<Data.Dtos.MsgBizTypeDto>> GetMsgBizTypeList(QueryCondition queryCondition)
        {
            var result = _Service.GetMsgBizTypeList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ת����Ϣ
        /// </summary>
        /// <param name="msgId">��ϢID</param>
        /// <param name="currentUserId">��ǰ�û�ID</param>
        /// <param name="userIds">ת���û�</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult ForwardMsg(int msgId, int currentUserId, List<int> userIds)
        {
            _Service.ForwardMsg(msgId, currentUserId, userIds);
            return ExecResult.Success();
        }

        /// <summary>
        /// ɾ����Ϣ
        /// </summary>
        /// <param name="id">��ϢID</param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult DeleteMsg(int id, int userId)
        {
            _Service.DeleteMsg(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����ID��ȡ��Ϣ
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<Data.Dtos.MsgDto> GetMsgById(int id)
        {
            var result = _Service.GetMsgById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ������ѯ
        /// </summary>
        /// <param name="queryCondition">���ˡ����򡢷�ҳ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<Data.Dtos.ReceiveMsgDto>> GetReceiveMsgList(QueryCondition queryCondition)
        {
            var result = _Service.GetReceiveMsgList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// �ظ���Ϣ
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult ReplyMsg(MsgReplyRecordDto entity)
        {
            _Service.ReplyMsg(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ��ȡ��Ϣ
        /// </summary>
        /// <param name="id">��ϢID</param>
        /// <param name="userId">��ǰ�û�ID</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult ReadMsg(int id, int userId)
        {
            _Service.ReadMsg(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// ȫ���Ѷ�
        /// </summary>
        /// <param name="userId">��ǰ�û�ID</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult ReadMsgAll(int userId)
        {
            _Service.ReadMsgAll(userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// �����Ѷ�
        /// </summary>
        /// <param name="ids">ѡ�����ϢID</param>
        /// <param name="userId">��ǰ�û�ID</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult ReadMsgBatch(List<int> ids, int userId)
        {
            _Service.ReadMsgBatch(ids, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����ɾ��
        /// </summary>
        /// <param name="ids">ѡ�����ϢID</param>
        /// <param name="userId">��ǰ�û�ID</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult DeleteMsgBatch(List<int> ids, int userId)
        {
            _Service.DeleteMsgBatch(ids, userId);
            return ExecResult.Success();
        }
    }
}

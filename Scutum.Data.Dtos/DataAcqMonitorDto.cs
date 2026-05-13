using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public class DataAcqMonitorDto
    {
        public int DataAcqStatus { get; set; }

        public int LastCommitTagCount { get; set; }

        public DateTime LastCommitDateTime { get; set; }

        public int OriginalTagCount_IO { get; set; }

        public int OriginalTagCount_Sys { get; set; }

        public int OriginalTagCount_User { get; set; }

        public int OriginalTagCount_Cal { get; set; }

        public int BufferTagCount { get; set; }

        public int PendingTagCount { get; set; }

        public List<ClientMonitorDto> Sbis { get; set; } = new List<ClientMonitorDto>();

        public List<ServerMonitorDto> Nbis { get; set; } = new List<ServerMonitorDto>();
    }

    public class ClientMonitorDto
    {
        public string ClientType { get; set; }

        public string ClientHost { get; set; }

        public bool RunningStatus { get; set; }

        public bool ConnectStatus { get; set; }

        public int TagCount { get; set; }
    }

    public class ServerMonitorDto
    {
        public string ServerType { get; set; }

        public int ServerPort { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public bool RunningStatus { get; set; }

        public bool ConnectStatus { get; set; }

        public List<Client> Client { get; set; } = new List<Client>();
    }

    public class Client
    {
        public string ClientId { get; set; }

        public bool Status { get; set; }
    }
}

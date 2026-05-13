using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ChannelDto
{
    public int ChannelId { get; set; }

    public int ChannelType { get; set; }

    public string ChannelName { get; set; }

    public int ScanInterval { get; set; }

    public int ScanType { get; set; }

    public int TimeoutInterval { get; set; }

    public int RetryTimes { get; set; }

    public int AutoRecoveryInterval { get; set; }

    public string Memo { get; set; }

    public SerialChannelDto SerialChannel { get; set; }

    public TcpipChannelDto TcpipChannel { get; set; }
}

public partial class SerialChannelDto
{
    public int SerialChannelId { get; set; }

    public int ChannelId { get; set; }

    public string PortName { get; set; }

    public int BaudRate { get; set; }

    public int Parity { get; set; }

    public int DataBits { get; set; }

    public int StopBits { get; set; }

    public int Handshake { get; set; }
}

public partial class TcpipChannelDto
{
    public int TcpipChannelId { get; set; }

    public int ChannelId { get; set; }

    public string IPAddress { get; set; }

    public int Port { get; set; }
}

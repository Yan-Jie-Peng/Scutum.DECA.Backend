using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MqttServerDto
{
    public int MqttServerId { get; set; }

    public string IPAddress { get; set; }

    public int Port { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }

    public int Internal { get; set; }

    public bool IsEnable { get; set; }

    public string Memo { get; set; }
}

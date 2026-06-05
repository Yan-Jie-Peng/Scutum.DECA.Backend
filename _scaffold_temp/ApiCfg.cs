using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ApiCfg
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int HttpMethod { get; set; }

    public string Url { get; set; }

    public int Protocol { get; set; }

    public int TimeOut { get; set; }

    public int RetryCount { get; set; }

    public string RetryStrategy { get; set; }

    public string CircuitBreaker { get; set; }

    public string AuthCfg { get; set; }

    public string DataTransformCfg { get; set; }
}

using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class CustomerDto
{
    public int CustomerId { get; set; }

    public string CustomerCode { get; set; }

    public string CustomerName { get; set; }

    public string CustomerShortName { get; set; }

    public string Memo { get; set; }
}

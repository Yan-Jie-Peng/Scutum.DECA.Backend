using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string CustomerCode { get; set; }

    public string CustomerName { get; set; }

    public string CustomerShortName { get; set; }

    public string Memo { get; set; }
}

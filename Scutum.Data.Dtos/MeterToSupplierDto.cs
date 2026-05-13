using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MeterToSupplierDto
{
    public int Id { get; set; }

    public int MeterId { get; set; }

    public int SupplierId { get; set; }
}

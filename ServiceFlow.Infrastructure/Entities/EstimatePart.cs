using System;
using System.Collections.Generic;

namespace ServiceFlow.Infrastructure.Entities;

public partial class EstimatePart
{
    public int EstimatePartId { get; set; }

    public int EstimateId { get; set; }

    public string PartName { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public virtual Estimate Estimate { get; set; } = null!;
}

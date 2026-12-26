using System;
using System.Collections.Generic;

namespace ServiceFlow.Infrastructure.Entities;

public partial class Customer
{
    public int PersonId { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<RequestService> RequestServices { get; set; } = new List<RequestService>();
}

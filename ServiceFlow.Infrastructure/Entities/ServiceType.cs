using System;
using System.Collections.Generic;

namespace ServiceFlow.Infrastructure.Entities;

public partial class ServiceType
{
    public int ServiceTypeId { get; set; }

    public string ServiceType1 { get; set; } = null!;

    public decimal DefaultVisitFee { get; set; }

    public bool IsActive { get; set; }

    public short DefaultDurationMinutes { get; set; }

    public virtual ICollection<RequestService> RequestServices { get; set; } = new List<RequestService>();

    public virtual ICollection<User> TechnicianUsers { get; set; } = new List<User>();
}

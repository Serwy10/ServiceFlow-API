using System;
using System.Collections.Generic;

namespace ServiceFlow.Infrastructure.Entities;

public partial class RequestService
{
    public int ServiceId { get; set; }

    public int CustomerId { get; set; }

    public int ServiceTypeId { get; set; }

    public string Description { get; set; } = null!;

    public DateTime PreferredVisitStart { get; set; }

    public DateTime PreferredVisitEnd { get; set; }

    public string ServiceCity { get; set; } = null!;

    public string ServiceAddress { get; set; } = null!;

    public DateTime RequestedAt { get; set; }

    public byte Status { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Customer Customer { get; set; } = null!;

    public virtual ServiceType ServiceType { get; set; } = null!;
}

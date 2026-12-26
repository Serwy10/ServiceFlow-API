using System;
using System.Collections.Generic;

namespace ServiceFlow.Infrastructure.Entities;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public int ServiceRequestId { get; set; }

    public int AssignedByEmployeeId { get; set; }

    public int TechnicanId { get; set; }

    public DateTime AppointmentTime { get; set; }

    public short DurationMinutes { get; set; }

    public decimal VisitFee { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User AssignedByEmployee { get; set; } = null!;

    public virtual Estimate? Estimate { get; set; }

    public virtual RequestService ServiceRequest { get; set; } = null!;

    public virtual User Technican { get; set; } = null!;
}

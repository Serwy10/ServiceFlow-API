using System;
using System.Collections.Generic;

namespace ServiceFlow.Infrastructure.Entities;

public partial class Estimate
{
    public int EstimateId { get; set; }

    public int AppointmentId { get; set; }

    public string Diagnosis { get; set; } = null!;

    public decimal LaborCost { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? RespondedAt { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual ICollection<EstimatePart> EstimateParts { get; set; } = new List<EstimatePart>();
}

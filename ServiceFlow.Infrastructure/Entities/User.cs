using System;
using System.Collections.Generic;

namespace ServiceFlow.Infrastructure.Entities;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string HashedPassword { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int PersonId { get; set; }

    public virtual ICollection<Appointment> AppointmentAssignedByEmployees { get; set; } = new List<Appointment>();

    public virtual ICollection<Appointment> AppointmentTechnicans { get; set; } = new List<Appointment>();

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();

    public virtual ICollection<ServiceType> ServiceTypes { get; set; } = new List<ServiceType>();
}

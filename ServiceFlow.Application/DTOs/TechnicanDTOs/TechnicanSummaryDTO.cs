using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.DTOs.TechnicanDTOs
{
    public class TechnicanSummaryDTO
    {
        public int TechnicianId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Email { get; set; }
        public string City { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<TechnicanSpecializationsDTO> Specializations { get; set; } = new();

        public int ScheduledAppointments { get; set; }
    }
}

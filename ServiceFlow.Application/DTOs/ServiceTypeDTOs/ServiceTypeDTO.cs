using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.DTOs.ServiceTypeDTOs
{
    public class ServiceTypeDTO
    {
        public int ServiceTypeId { get; set; }
        public string ServiceTypeName { get; set; } = null!;
        public decimal DefaultVisitFee { get; set; }
        public short DefaultDurationMinutes { get; set; }
        public bool IsActive { get; set; }
    }
}

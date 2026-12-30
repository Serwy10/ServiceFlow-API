using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceFlow.Application.DTOs.ServiceTypeDTOs
{
    public class PartialUpdateServiceType
    {
        [MaxLength(100)]
        public string? serviceType { get; set; }


        [Range(0, 99999999)]
        public int? DefaultVisitFee { get; set; }


        [Range(10, 120)]
        public int? visitDurationMinutes { get; set; }
    }
}
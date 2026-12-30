using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceFlow.Application.DTOs.ServiceTypeDTOs
{
    public class CreateUpdateServiceType
    {
        [Required, MaxLength(100)]
        public string serviceType { get; set; } = null!;

        [Required]
        [Range(0, 99999999)]
        public int DefaultVisitFee { get; set; }


        [Required]
        [Range(10, 120)]
        public int visitDurationMinutes {  get; set; }

    }
}

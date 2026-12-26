using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceFlow.Application.DTOs
{
    public class PutpersonalInfoDTO
    {
        public int personID { get; set; }
        [Required]
        public string firstName { get; set; } = null!;
        [Required]
        public string lastName { get; set; } = null!;
        [Required]
        public string phoneNumber { get; set; } = null!;
        public string? Email { get; set; }

        [Required]
        public string city { get; set; } = null!;
    }
}

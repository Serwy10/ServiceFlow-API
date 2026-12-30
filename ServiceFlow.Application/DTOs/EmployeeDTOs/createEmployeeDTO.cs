using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceFlow.Application.DTOs.EmployeeDTOs
{
    public class createEmployeeDTO
    {
        [Required, MaxLength(100)]
        public string firstName { get; set; } = null!;

        [Required, MaxLength(100)]
        public string lastName { get; set; } = null!;

        [Required, MaxLength(20)]
        public string phoneNumber { get; set; } = null!;

        [EmailAddress]
        [MaxLength(254)]
        public string? email { get; set; }

        [Required, MaxLength(100)]
        public string city { get; set; } = null!;

        [Required, MaxLength(100)]
        public string userName { get; set; } = null!;

        [Required]
        public string password { get; set; } = null!;
    }
}

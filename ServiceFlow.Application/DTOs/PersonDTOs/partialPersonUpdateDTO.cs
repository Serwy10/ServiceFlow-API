using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceFlow.Application.DTOs.PersonDTOs
{
    public class partialPersonUpdateDTO
    {
        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [EmailAddress]
        [MaxLength(254)]
        public string? Email { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }
    }
}

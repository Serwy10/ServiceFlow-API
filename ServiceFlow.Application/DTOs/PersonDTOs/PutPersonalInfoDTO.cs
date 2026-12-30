using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceFlow.Application.DTOs.PersonDTOs
{
    public class PutpersonalInfoDTO
    {
        [Required]
        [MaxLength(100)]
        public string firstName { get; set; } = null!;
        [Required]
        [MaxLength(100)]
        public string lastName { get; set; } = null!;
        [EmailAddress]
        [MaxLength(254)]
        public string? email { get; set; }
        [Required]
        [MaxLength(20)]
        public string phone { get; set; } = null!;
        [Required]
        [MaxLength(100)]
        public string city {  get; set; } = null!;



       
    }
}

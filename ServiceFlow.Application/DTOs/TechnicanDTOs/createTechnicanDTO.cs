using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace ServiceFlow.Application.DTOs.TechnicanDTOs
{
    public class createTechnicanDTO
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
        public string city { get; set; }

        [Required,MaxLength(100)]
        public string userName { get; set; }

        [Required]
        public string password { get; set; }

        [Required]
        [MinLength(1,ErrorMessage ="Technican should have atleast 1 specialization")]
        public List<int> ServiceTypeIds { get; set; } = new();

    }
}

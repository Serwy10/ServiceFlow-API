using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceFlow.Application.DTOs
{
    public class changePasswordDTO
    {
        [Required]
        public string currentPassword { get; set; } = null!;

        [Required]
        public string newPassword { get; set; } = null!;
    }
}

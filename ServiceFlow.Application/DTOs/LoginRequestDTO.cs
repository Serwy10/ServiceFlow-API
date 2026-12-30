using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceFlow.Application.DTOs
{
    public class LoginRequestDTO
    {

        [Required]
        public string username { get; set; } = null!;

        [Required]
        public string password { get; set; } = null!;
    }
}

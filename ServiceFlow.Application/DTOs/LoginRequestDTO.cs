using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.DTOs
{
    public class LoginRequestDTO
    {
        public string username { get; set; } = null!;
        public string password { get; set; } = null!;
    }
}

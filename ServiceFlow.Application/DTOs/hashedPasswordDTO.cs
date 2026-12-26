using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.DTOs
{
    public class hashedPasswordDTO
    {
        public string hashedPassword { get; set; } = null!;
        public string userName { get; set; } = null!;

    }
}

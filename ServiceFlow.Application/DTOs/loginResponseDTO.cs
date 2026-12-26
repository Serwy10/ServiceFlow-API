using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.DTOs
{
    public class loginResponseDTO
    {
        public string accsessToken { get; }
        public string refreshToken { get; }
        public loginResponseDTO(string accessToken,string refreshToken)
        {
            accsessToken = accessToken;
            this.refreshToken = refreshToken;

        }
    }
}

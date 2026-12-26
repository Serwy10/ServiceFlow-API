using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Models;

namespace ServiceFlow.Application.DTOs
{
    public class RefreshResultDTO
    {
        public string refreshToken { get; }
        public MUser user { get; }

        public RefreshResultDTO(string refreshToken, MUser user)
        {
            this.refreshToken = refreshToken;
            this.user = user;
        }
    }
}

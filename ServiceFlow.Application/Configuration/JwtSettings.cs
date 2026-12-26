using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.Configuration
{
    public class JwtSettings
    {
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int ExpirationMinutes { get; set; }
        public string SecretKey { get; set; }

        public int RefreshTokenExpirationDays { get; set; }
    }
}

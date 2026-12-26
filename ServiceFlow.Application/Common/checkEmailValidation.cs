using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Application.Common
{
    internal class checkEmailValidation
    {
        public static bool IsValidEmail(string? email)
        {
            return !string.IsNullOrWhiteSpace(email)
                && new EmailAddressAttribute().IsValid(email);
        }
    }
}

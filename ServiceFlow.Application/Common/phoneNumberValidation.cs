using System;
using System.Collections.Generic;
using System.Text;
using PhoneNumbers;

namespace ServiceFlow.Application.Common
{
    internal class phoneNumberValidation
    {
        internal static string? NormalizePhoneNumber(
    string phone, string defaultRegion = "IT")
        {
            var phoneUtil = PhoneNumberUtil.GetInstance();

            try
            {
                var number = phoneUtil.Parse(phone, defaultRegion);

                if (!phoneUtil.IsValidNumber(number))
                    return null;

                return phoneUtil.Format(
                    number,
                    PhoneNumberFormat.E164);
            }
            catch (NumberParseException)
            {
                return null;
            }
        }
    }
}

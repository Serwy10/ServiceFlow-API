using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace ServiceFlow.Application.Common
{
    internal class passwordUtilites
    {
      private static int passwordLegnth = 10;
        

        internal static Result isvalid(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return Result.Failure(enErrorType.validation,"invalid Password");
            if (password.Length < passwordLegnth)
                return Result.Failure(enErrorType.validation, "Password should be atleast 10 chars");
            if (password.Count(c => char.IsAsciiLetterUpper(c)) == 0)
                return Result.Failure(enErrorType.validation, "Password Should contains atLeast 1 capital letter");
            if (password.Count(c => char.IsAsciiDigit(c)) == 0)
                return Result.Failure(enErrorType.validation, "Password should contain at least 1 digit");

            return Result.Success();

        }

        internal static string hashPassword(string userName,string password)
        {
            PasswordHasher<string> hasher = new PasswordHasher<string>();
            return hasher.HashPassword(userName, password);
        }

        internal static bool verifyPassword(string userName, string password, string hashedPassword)
        {
            PasswordHasher<string> hasher = new PasswordHasher<string>();
            var result = hasher.VerifyHashedPassword(userName, hashedPassword, password);
            return result != PasswordVerificationResult.Failed;
        }


    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ServiceFlow.Infrastructure
{
    internal class Utility
    {

        

        public static async Task<bool> isPhoneNumberExist(string phoneNumber,ServiceFlowDbContext context)
        {
            return await context.People.AnyAsync(p => p.PhoneNumber == phoneNumber);
        }

        public static async Task<bool> isEmailExist(string email, ServiceFlowDbContext context)
        {
            return await context.People.AnyAsync(p => p.Email == email);
        }

        public static async Task<bool> isUserNameExist(string userName, ServiceFlowDbContext context)
        {
            return await context.Users.AnyAsync(u => u.UserName == userName);
        }



        public static async Task<bool> isPhoneNumberExist(int personID,string phoneNumber, ServiceFlowDbContext context)
        {
            return await context.People.AnyAsync(p => p.PhoneNumber == phoneNumber && p.PersonId != personID);
        }

        public static async Task<bool> isEmailExist(int personID,string email, ServiceFlowDbContext context)
        {
            return await context.People.AnyAsync(p => p.Email == email && p.PersonId != personID);
        }

        public static async Task<bool> isUserNameExist(int personID,string userName, ServiceFlowDbContext context)
        {
            return await context.Users.AnyAsync(u => u.UserName == userName && u.PersonId != personID);
        }
    }
}

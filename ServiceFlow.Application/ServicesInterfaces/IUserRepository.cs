using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.Models;

namespace ServiceFlow.Application.ServicesInterfaces
{
    public interface IUserRepository
    {

        public Task<Result<int>> GetPersonIdForUserInRoleAsync( int userId, enRole role);

        public Task<Result>ModifyUserName(int userID, string NewUserName);
        public Task<Result> Activate(int userID, enRole role);
        public Task<Result> DeActivate(int userID, enRole role);


      }
}

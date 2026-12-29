using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;

namespace ServiceFlow.Application.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepo;
        public UserService(IUserRepository userRepository) { _userRepo = userRepository; }


        public async Task<Result<int>> GetPersonIdForUserInRoleAsync(int userID, enRole role)
        {

            return await _userRepo.GetPersonIdForUserInRoleAsync(userID,role);

            
        }

        public async Task<Result>ActivateUser(int userID, enRole role)
        {
            return await _userRepo.Activate(userID,role);
        }

        public async Task<Result>DeActivateUser(int userID, enRole role)
        {
            return await _userRepo.DeActivate(userID,role);
        }
    }
}

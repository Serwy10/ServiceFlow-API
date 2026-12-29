using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;

namespace ServiceFlow.Infrastructure.Repositories
{
    public class userRepository : IUserRepository
    {
        private readonly ServiceFlowDbContext _dbContext;
        public userRepository(ServiceFlowDbContext context) { _dbContext = context; }

       async Task<Result> IUserRepository.Activate(int userID, enRole role)
        {
            int affectedRows =await _dbContext.Users.Where(u => u.UserId == userID && u.Roles.Any(r => r.RoleId == (int)role))
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, true));

            if (affectedRows != 1)
                return Result.Failure(enErrorType.notfound, $"No {role.ToString()} exists with that ID");

            return Result.Success();
        }

       async Task<Result> IUserRepository.DeActivate(int userID, enRole role)
        {
            int affectedRows = await _dbContext.Users.Where(u => u.UserId == userID && u.Roles.Any(r => r.RoleId == (int)role))
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, false));

            if (affectedRows != 1)
                return Result.Failure(enErrorType.notfound, $"No {role.ToString()} exists with that ID");

            return Result.Success();
        }

        async Task<Result<int>> IUserRepository.GetPersonIdForUserInRoleAsync(int userId, enRole role)
        {
            var personId =await _dbContext.Users.Where(u => u.UserId == userId && u.Roles.Any(r => r.RoleId == (int)role)).Select(u => u.PersonId).FirstOrDefaultAsync();

            if (personId == default)
                return Result<int>.Failure(enErrorType.notfound, $"No {role.ToString()} exist with that ID");

            return Result<int>.Success(personId);
        }

        Task<Result> IUserRepository.ModifyUserName(int userID, string NewUserName)
        {
            throw new NotImplementedException();
        }
    }
}

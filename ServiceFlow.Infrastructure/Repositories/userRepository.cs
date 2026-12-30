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
        private readonly IAuthRepository _authRepo;
  
        public userRepository(ServiceFlowDbContext context,IAuthRepository authrepo) { _dbContext = context; _authRepo = authrepo; }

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
          await using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {

                int affectedRows = await _dbContext.Users.Where(u => u.UserId == userID && u.Roles.Any(r => r.RoleId == (int)role))
                    .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, false));

                if (affectedRows != 1)
                {
                    await transaction.RollbackAsync();
                    return Result.Failure(enErrorType.notfound, $"No {role.ToString()} exists with that ID");
                }

                await _authRepo.revokeAllRefreshTokens(userID);
                await transaction.CommitAsync();
            }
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

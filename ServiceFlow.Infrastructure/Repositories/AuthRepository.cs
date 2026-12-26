using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;
using ServiceFlow.Infrastructure.Entities;

namespace ServiceFlow.Infrastructure.Repositories
{
    public class AuthRepository:IAuthRepository
    {
        private ServiceFlowDbContext _context;
        public AuthRepository(ServiceFlowDbContext context)
        {
            _context = context;
        }

        async Task<Result<hashedPasswordDTO>> IAuthRepository.getUserHashedPassword(int userID)
        {
            var hashedPasswordDTO=await _context.Users.Where(u=>u.UserId == userID).
                Select(u =>new hashedPasswordDTO(){ hashedPassword = u.HashedPassword, userName = u.UserName}).FirstOrDefaultAsync();
            if(hashedPasswordDTO == null)
            {
                return Result<hashedPasswordDTO>.Failure(enErrorType.notfound, "User not found");
            }
            return Result<hashedPasswordDTO>.Success(hashedPasswordDTO);
        }

        async Task<Result<MUser>> IAuthRepository.LoginAsync(LoginRequestDTO loginDTO)
        {
            
            var user=await _context.Users.Include(u=>u.Roles).AsNoTracking().FirstOrDefaultAsync(u => u.UserName == loginDTO.username);

            if (user == null )
                return Result<MUser>.Failure(enErrorType.notfound, "User not found");
            

            if(!user.IsActive)
                return Result<MUser>.Failure(enErrorType.validation, "User not Active");

            List<enRole> roles =user.Roles.Select(r =>(enRole) r.RoleId).ToList();

            MUser mUser = new MUser(user.UserName, user.HashedPassword, user.IsActive, user.CreatedAt, roles) {userID=user.UserId , personID=user.PersonId};
          

            return Result<MUser>.Success(mUser);
        }


        public async Task revokeAllRefreshTokens(int userID)
        {
            await _context.RefreshTokens.Where(r => r.UserId == userID).ExecuteUpdateAsync(s => s.SetProperty(r => r.RevokedAt, DateTime.UtcNow));
        }

        private async Task<Result> ChangePasswordAsync(int userID,string expectedHashedPassword ,string newHashedPassword)
        {

            int affectedRows=await _context.Users.Where(u=>u.UserId == userID && u.HashedPassword==expectedHashedPassword).
                ExecuteUpdateAsync(s=>s.SetProperty(u=>u.HashedPassword,newHashedPassword));

            if (affectedRows == 0)
                return Result.Failure(enErrorType.conflict, "Invalid Password");

            return Result.Success();

            //var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userID);
            //if (user == null)
            //{
            //    return Result.Failure(enErrorType.notfound, "User not found");
            //}
            //user.HashedPassword = newHashedPassword;
            //int rowsAffected = await _context.SaveChangesAsync();
            //if (rowsAffected > 0)
            //{
            //    return Result.Success();
            //}
            //else
            //{
            //    return Result.Failure(enErrorType.internalServerError, "Failed to change password");
            //}
        }

        public async Task<Result> ChangePasswordAsyncAndRevokeRelatedTokens(int userID,string expectedHashedPassword ,string newHashedPassword)
        {
            using( var transaction= await _context.Database.BeginTransactionAsync())
            {


                Result result = await ChangePasswordAsync(userID, expectedHashedPassword, newHashedPassword);

                if (!result.isSuccsess)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

                await revokeAllRefreshTokens(userID);

                await transaction.CommitAsync();

                return Result.Success();

               

            }
        }

        public async Task<Result<int>> getUserID(string userName)
        {

            int userID =await _context.Users.Where(u => u.UserName == userName).Select(u => u.UserId).FirstOrDefaultAsync();

            if (userID == default)
                return Result<int>.Failure(enErrorType.notfound, $"user with userName {userName} not found");

            return Result<int>.Success(userID);
        }

        public async Task RevokeRefreshTokens(int userID)
        {
            await _context.RefreshTokens.Where(r => r.UserId == userID && r.RevokedAt==null)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.RevokedAt, DateTime.UtcNow));
        }


        public async Task<Result> RefreshOperation(byte[] tokenToRevoke, byte[]tokenToStore,int userID,int expireAfter)
        {

           await using(var transaction = await _context.Database.BeginTransactionAsync())
            {
                Result result = await RevokeRefreshToken(tokenToRevoke);

                if (!result.isSuccsess)
                {
                   await  transaction.RollbackAsync();
                    return result;
                }

                result = await storeRefreshToken(tokenToStore, userID, expireAfter);

                if(!result.isSuccsess)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

                await transaction.CommitAsync();

                return result;
            }
        }

        public async Task<Result> storeRefreshToken(byte[]hashedToken,int userID,int expireAfter)
        {

            RefreshToken refreshToken = new RefreshToken() {UserId=userID,TokenHash=hashedToken,ExpiresAt=DateTime.UtcNow.AddDays(expireAfter) };

            _context.Add(refreshToken);

            await _context.SaveChangesAsync();

            return Result.Success();

        }

        public async Task<Result> RevokeRefreshToken(byte[] hashedToken)
        {
            int affectedRows=await _context.RefreshTokens.Where(r=>r.TokenHash.SequenceEqual(hashedToken) && r.ExpiresAt>DateTime.UtcNow && r.RevokedAt==null
            &&r.User.IsActive)
                .ExecuteUpdateAsync(s=>s.SetProperty(r=>r.RevokedAt,DateTime.UtcNow));

            if (affectedRows == 0)
                return Result.Failure(enErrorType.unauthorized, "invalid Token");

            return Result.Success();
        }

        public async Task<MUser?> isTokenValid(byte[] hashedToken)
        {
            var user  = await _context.RefreshTokens
                .Where(r => r.TokenHash.SequenceEqual(hashedToken) && r.RevokedAt == null && r.ExpiresAt > DateTime.UtcNow && r.User.IsActive)
                .Select(r=>r.User).FirstOrDefaultAsync();

            if (user == null)
                return null;

            var roles=user.Roles.Select(r=>(enRole)r.RoleId).ToList();

            MUser user1 = new MUser(user.UserId, user.UserName, user.HashedPassword, user.IsActive, user.CreatedAt, roles, user.PersonId);

            return user1;
        }

        public async Task RevokeRefreshToken(byte[] hashedToken, int userID)
        {

            await _context.RefreshTokens.Where(r => r.UserId == userID && r.TokenHash == hashedToken && r.RevokedAt == null).
                ExecuteUpdateAsync(s => s.SetProperty(r => r.RevokedAt, DateTime.UtcNow));

        }


    }
}


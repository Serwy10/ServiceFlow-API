using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;


namespace ServiceFlow.Application.Services
{
    public class AuthService
    {
        private readonly IAuthRepository _AuthRepository;
        
        public AuthService(IAuthRepository AuthRepository)
        {
            _AuthRepository = AuthRepository;
        }

        public async Task<Result<MUser>> LoginAsync(LoginRequestDTO loginDTO)
        {
            Result<MUser> result = await _AuthRepository.LoginAsync(loginDTO);
           
            if(!result.isSuccsess)
                return Result<MUser>.Failure(result.errorType.Value,result.errorMessage);

            MUser user=result.value!;

            if (user != null)
            {
                bool isvalid = passwordUtilites.verifyPassword(user.userName, loginDTO.password, user.hashedPassword);
                return isvalid ? Result<MUser>.Success(user) : Result<MUser>.Failure(enErrorType.notfound, "Invalied Credentials");
            }

            return Result<MUser>.Failure(enErrorType.internalServerError, "An error Occured");

        }

        public async Task<Result> ChangePasswordAsync(int userID, changePasswordDTO passwordDTO)
        {
            Result<hashedPasswordDTO> Result =await _AuthRepository.getUserHashedPassword(userID);
            if(!Result.isSuccsess)
                return Common.Result.Failure(Result.errorType.Value, Result.errorMessage);

            hashedPasswordDTO hashedPasswordDTO = Result.value!;



            bool verified = passwordUtilites.verifyPassword(hashedPasswordDTO.userName, passwordDTO.currentPassword, hashedPasswordDTO.hashedPassword);

            if(!verified)
                return Common.Result.Failure(enErrorType.unauthorized, "Current password is incorrect");

            Result passwordResult = passwordUtilites.isvalid(passwordDTO.newPassword);

            if(!passwordResult.isSuccsess)
                return Common.Result.Failure(passwordResult.errorType.Value, passwordResult.errorMessage);


            await revokeAllRefreshTokens(userID);

            string hashedPassword = passwordUtilites.hashPassword(hashedPasswordDTO.userName, passwordDTO.newPassword);


            return await _AuthRepository.ChangePasswordAsyncAndRevokeRelatedTokens(userID,hashedPasswordDTO.hashedPassword ,hashedPassword);


        }

      

        private async Task revokeAllRefreshTokens(int userID)
        {
            await _AuthRepository.revokeAllRefreshTokens(userID);
        }
    }
}

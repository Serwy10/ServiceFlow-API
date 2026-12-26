using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.Models;

namespace ServiceFlow.Application.ServicesInterfaces
{
    public interface IAuthRepository
    {

        public Task<Result<MUser>> LoginAsync(LoginRequestDTO loginDTO);

        public Task<Result<hashedPasswordDTO>> getUserHashedPassword(int userID);

        public Task revokeAllRefreshTokens(int userID);

        public Task<Result<int>> getUserID(string userName);

        public Task RevokeRefreshTokens(int userID);

        public Task<Result> storeRefreshToken(byte[] hashedToken, int userID, int expireAfter);

        public Task<Result> RevokeRefreshToken(byte[] hashedToken);

        public Task<Result> ChangePasswordAsyncAndRevokeRelatedTokens(int userID, string expectedHashedPassword, string newHashedPassword);

        public Task<Result> RefreshOperation(byte[] tokenToRevoke, byte[] tokenToStore, int userID, int expireAfter);


        public  Task<MUser?> isTokenValid(byte[] hashedToken);

        public  Task RevokeRefreshToken(byte[] hashedToken, int userID);

    }
}

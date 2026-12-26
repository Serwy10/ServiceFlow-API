using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.Configuration;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;
namespace ServiceFlow.Application.Services
{
    public class TokenService
    {
        private readonly IOptions<JwtSettings> _jwtSettings;
        private readonly IAuthRepository _authRepository;
        public TokenService(IOptions<JwtSettings> jwtSettings, IAuthRepository authRepository) {

            _jwtSettings = jwtSettings;
            _authRepository = authRepository;
        }

        public string GenerateJWTToken(MUser user)
        {
            var claims = new List<Claim>
          {
               new Claim(ClaimTypes.NameIdentifier, user.userID.ToString()),
               new Claim("personID", user.personID.ToString()),

        };
            claims.AddRange(user.Roles.Select(role =>
              new Claim(ClaimTypes.Role, role.ToString())));
            var key = _jwtSettings.Value.SecretKey;

            var security = new SymmetricSecurityKey(Convert.FromBase64String(key));

            var creds = new SigningCredentials(security, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(

                issuer: _jwtSettings.Value.Issuer,
                audience: _jwtSettings.Value.Audience,
                claims: claims,
                   expires: DateTime.Now.AddMinutes(_jwtSettings.Value.ExpirationMinutes),
            signingCredentials: creds

                );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        private byte[] hashRefreshToken(string refreshToken)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(refreshToken);
                var hash = sha256.ComputeHash(bytes);
                return hash;
            }
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }


        public async Task<Result<loginResponseDTO>> getLoginTokens(MUser user)
        {
            string JWTToken = GenerateJWTToken(user);

            string refreshToken = GenerateRefreshToken();

            byte[] hashedToken = hashRefreshToken(refreshToken);

            Result result = await _authRepository.storeRefreshToken(hashedToken, user.userID, _jwtSettings.Value.RefreshTokenExpirationDays);

            if (result.isSuccsess)
                return Result<loginResponseDTO>.Success(new loginResponseDTO(JWTToken, refreshToken));

            return Result<loginResponseDTO>.Failure(enErrorType.internalServerError, "error Occured while generate Tokens");

    } 

        public async Task<Result<loginResponseDTO>>refreshOperation(string refreshToken)
        {
            byte[] hashedToRevoke = hashRefreshToken(refreshToken);
            MUser? user = await _authRepository.isTokenValid(hashedToRevoke);

            if (user == null)
                return Result<loginResponseDTO>.Failure(enErrorType.unauthorized, "InValid Token");

            string newRefreshToken = GenerateRefreshToken();
            byte[] hashedToStore = hashRefreshToken(newRefreshToken);

            Result result=await _authRepository.RefreshOperation(hashedToRevoke,hashedToStore,user.userID, _jwtSettings.Value.RefreshTokenExpirationDays);

            if (!result.isSuccsess)
                return Result<loginResponseDTO>.Failure(result.errorType.Value, result.errorMessage);

            string jwtToken = GenerateJWTToken(user);

            return Result<loginResponseDTO>.Success(new loginResponseDTO(jwtToken, newRefreshToken));

        }


        public async Task revokeRefreshToken(string refreshToken,int userID)
        {
            byte[] hashedToken = hashRefreshToken(refreshToken);
            await _authRepository.RevokeRefreshToken(hashedToken, userID);
        }
    }
}

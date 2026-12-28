using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ServiceFlow.Application;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.Configuration;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.DTOs.CustomerDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.Services;
using ServiceFlow.Infrastructure;

namespace ServiceFlow.API.Controllers
{
    [Route("api/Auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private CustomerService _customerService;
        private AuthService _authService;

        private readonly TokenService _tokenService;

        
        public AuthController(CustomerService customerService,AuthService authService,TokenService tokenService)
        {
            _customerService = customerService;
            _authService = authService;
            _tokenService = tokenService;
            
        }

        [HttpPost("Register")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Result<int>>> Register(createOnlineCustomerDTO customerDTO)
        {
          
            Result result = _customerService.checkValidData(customerDTO.phoneNumber, customerDTO.email);
            if(!result.isSuccsess)
            {
                return BadRequest(result);
            }

          Result<int>addResult=  await _customerService.addNewCustomerOnline(customerDTO, encustType.online);

            if (!addResult.isSuccsess)
            {
                return addResult switch
                {
                    { errorType: enErrorType.conflict } => Conflict(addResult),
                    { errorType: enErrorType.validation } => BadRequest(addResult),
                    { errorType: enErrorType.internalServerError } => StatusCode(StatusCodes.Status500InternalServerError, addResult),
                    _ => BadRequest(addResult)
                };
            }

            return CreatedAtRoute("GetCustomer", new { personID = addResult.value }, addResult);
            
        }


        [HttpPost("Login")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Result<loginResponseDTO>>> Login(LoginRequestDTO loginDTO)
        {

            if(string.IsNullOrWhiteSpace(loginDTO.username) || string.IsNullOrWhiteSpace(loginDTO.password))
            {
                return BadRequest(Result<loginResponseDTO>.Failure(enErrorType.validation, "Username and password are required."));
            }

            var result = await _authService.LoginAsync(loginDTO);
            if (!result.isSuccsess)
            {
                if(result.errorType == enErrorType.notfound)
                    return Unauthorized(result);
                else
                    return StatusCode(StatusCodes.Status500InternalServerError, result);
            }

            MUser user = result.value!;
            if(user==null)
                return StatusCode(StatusCodes.Status500InternalServerError, Result<loginResponseDTO>.Failure(enErrorType.internalServerError, "An error Occured"));


          Result<loginResponseDTO>tokensResult=await _tokenService.getLoginTokens(user);

            if (!tokensResult.isSuccsess)
                return StatusCode( StatusCodes.Status500InternalServerError, tokensResult);

            return Ok(tokensResult);

        }


        [HttpPost("Refresh")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Result<loginResponseDTO>>> RefreshToken([FromBody]string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return BadRequest(Result<string>.Failure(enErrorType.validation, "Refresh token is required."));
            }
            

            Result<loginResponseDTO>result=await _tokenService.refreshOperation(refreshToken);


            if (!result.isSuccsess)
            {
                return result switch
                {
                    { errorType: enErrorType.conflict } => Conflict(result),
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType: enErrorType.internalServerError } => StatusCode(StatusCodes.Status500InternalServerError, result),
                    { errorType: enErrorType.unauthorized } => Unauthorized( result),
                    _ => BadRequest(result)
                };
            }

            return Ok(result);


        }


        [HttpPost("Logout")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Logout([FromBody]string refreshToken)
        {
            if(string.IsNullOrWhiteSpace(refreshToken))
            {
                return BadRequest(Result<string>.Failure(enErrorType.validation, "Refresh token is required."));
            }

            if(!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out int userID))
                return Unauthorized();

            await _tokenService.revokeRefreshToken(refreshToken, userID);

            return NoContent();
        }

        [HttpPost("ChangePassword")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result>>ChangeUserPassword(changePasswordDTO passwordDTO)
        {
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int parsedUserID);

            if(parsedUserID == default)
            {
                return Unauthorized(Result.Failure(enErrorType.unauthorized, "Invalid user ID."));
            }

            Result result = await _authService.ChangePasswordAsync(parsedUserID, passwordDTO);

            if (!result.isSuccsess)
            {
               return result switch 
                {
                    { errorType: enErrorType.unauthorized } => Unauthorized(result),
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType: enErrorType.internalServerError } => StatusCode(StatusCodes.Status500InternalServerError, result),
                    _ => BadRequest(result)
                };
            }

            return Ok(result);
        }
    }
}

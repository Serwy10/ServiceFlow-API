using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.ManagerDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.Services;

namespace ServiceFlow.API.Controllers
{
    [Authorize(Roles = "Manager")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public class ManagerController : BaseApiController
    {
        private readonly ManagerService _managerService;
        private readonly UserService _userService;

        public ManagerController(
            ManagerService managerService,
            UserService userService)
        {
            _managerService = managerService;
            _userService = userService;
        }


        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Result>> createManager(
            [FromBody] createManagerDTO managerDTO)
        {
            Result result =
                await _managerService.createManager(managerDTO);

            if (!result.isSuccsess)
                return HandleError(result);

            return Ok();
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<Result<ManagersListDTO>>>
            getManagers(
                [Range(1, 50)] int pageNumber = 1,
                [Range(1, 100)] int pageSize = 20,
                bool? isActive = null)
        {
            Result<ManagersListDTO> result =
                await _managerService.getManagers(
                    pageNumber,
                    pageSize,
                    isActive);

            if (!result.isSuccsess)
                return HandleError(result);

            return Ok(result);
        }


        [HttpPatch("Activate/{ManagerID}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result>> ActivateManager(
            [FromRoute][Range(1, int.MaxValue)] int ManagerID)
        {
            Result result =
                await _userService.ActivateUser(
                    ManagerID,
                    enRole.Manager);

            if (!result.isSuccsess)
                return HandleError(result);

            return NoContent();
        }


        [HttpPatch("DeActivate/{ManagerID}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Result>> DeActivateManager(
            [FromRoute][Range(1, int.MaxValue)] int ManagerID)
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int currentUserID))
                return Forbid();


            if (currentUserID == ManagerID)
                return Conflict(
                    Result.Failure(
                        enErrorType.conflict,
                        "You cannot deactivate your own account."));


            Result result =
                await _userService.DeActivateUser(
                    ManagerID,
                    enRole.Manager);

            if (!result.isSuccsess)
                return HandleError(result);

            return NoContent();
        }
    }
}
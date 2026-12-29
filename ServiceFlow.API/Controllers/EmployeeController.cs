using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.EmployeeDTOs;
using ServiceFlow.Application.DTOs.PersonDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.Services;

namespace ServiceFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _employeeService;
        private readonly PersonService _personService;
        private readonly UserService _userService;

        public EmployeeController(
            EmployeeService employeeService,
            PersonService personService,
            UserService userService)
        {
            _employeeService = employeeService;
            _personService = personService;
            _userService = userService;
        }


        [HttpPost]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Result>> createEmployee(
            [FromBody] createEmployeeDTO employeeDTO)
        {
            Result result =
                await _employeeService.createEmployee(employeeDTO);

            if (!result.isSuccsess)
                return HandleError(result);

            return Ok();
        }


        [HttpGet("{EmployeeID}", Name = "GetEmployeeDetails")]
        [Authorize(Policy = "EmployeeOwnerOrManager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result<EmployeeDTO>>>
            getEmployeeDetails(
                [FromRoute][Range(1, int.MaxValue)] int EmployeeID)
        {
            Result<EmployeeDTO> result =
                await _employeeService.getEmployeeDetails(EmployeeID);

            if (!result.isSuccsess)
                return HandleError(result);

            return Ok(result);
        }


        [HttpGet]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<Result<EmployeesListDTO>>>
            getEmployees(
                [Range(1, 50)] int pageNumber = 1,
                [Range(1, 100)] int pageSize = 20,
                bool? isActive = null)
        {
            Result<EmployeesListDTO> result =
                await _employeeService.getEmployees(
                    pageNumber,
                    pageSize,
                    isActive);

            if (!result.isSuccsess)
                return HandleError(result);

            return Ok(result);
        }


        [HttpPut("{EmployeeID}")]
        [Authorize(Policy = "EmployeeOwnerOrManager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Result>> updatePersonalInfo(
            [FromRoute][Range(1, int.MaxValue)] int EmployeeID,
            [FromBody] PutpersonalInfoDTO infoDTO)
        {
            Result<int> personResult =
                await _userService.GetPersonIdForUserInRoleAsync(
                    EmployeeID,
                    enRole.Employee);

            if (!personResult.isSuccsess)
                return HandleError(personResult);


            Result result =
                await _personService.updatePersonalInfo(
                    personResult.value,
                    infoDTO);

            if (!result.isSuccsess)
                return HandleError(result);

            return NoContent();
        }


        [HttpPatch("{EmployeeID}")]
        [Authorize(Policy = "EmployeeOwnerOrManager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Result>>
            partialUpdateEmployeePersonalInfo(
                [FromRoute][Range(1, int.MaxValue)] int EmployeeID,
                [FromBody] partialPersonUpdateDTO updateDTO)
        {
            Result<int> personResult =
                await _userService.GetPersonIdForUserInRoleAsync(
                    EmployeeID,
                    enRole.Employee);

            if (!personResult.isSuccsess)
                return HandleError(personResult);


            Result result =
                await _personService.partialUpdatePerson(
                    personResult.value,
                    updateDTO);

            if (!result.isSuccsess)
                return HandleError(result);

            return NoContent();
        }


        [HttpPatch("Activate/{EmployeeID}")]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result>> ActivateEmployee(
            [FromRoute][Range(1, int.MaxValue)] int EmployeeID)
        {
            Result result =
                await _userService.ActivateUser(
                    EmployeeID,
                    enRole.Employee);

            if (!result.isSuccsess)
                return HandleError(result);

            return NoContent();
        }


        [HttpPatch("DeActivate/{EmployeeID}")]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result>> DeActivateEmployee(
            [FromRoute][Range(1, int.MaxValue)] int EmployeeID)
        {
            Result result =
                await _userService.DeActivateUser(
                    EmployeeID,
                    enRole.Employee);

            if (!result.isSuccsess)
                return HandleError(result);

            return NoContent();
        }


        private ActionResult HandleError(Result result)
        {
            return result.errorType switch
            {
                enErrorType.notfound => NotFound(result),

                enErrorType.validation => BadRequest(result),

                enErrorType.conflict => Conflict(result),

                enErrorType.unauthorized => Unauthorized(result),

                enErrorType.forbidden => Forbid(),

                _ => StatusCode(
                    StatusCodes.Status500InternalServerError,
                    result)
            };
        }
    }
}
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.PersonDTOs;
using ServiceFlow.Application.DTOs.TechnicanDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.Services;

namespace ServiceFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechnicanController : ControllerBase
    {
        private readonly TechnicanService _technicanService;
        private readonly PersonService _personService;
        private readonly UserService _userService;
        public TechnicanController(TechnicanService technicanService, PersonService personService, UserService userService)
        { _technicanService = technicanService; _personService = personService; _userService = userService; }


        [HttpPost]
        [Authorize(Roles = "Manager,Employee")]
        public async Task<ActionResult<Result>> createTechnican(createTechnicanDTO technicanDTO)
        {

            Result result = await _technicanService.createTechnican(technicanDTO);

            if (!result.isSuccsess)
            {
                return result switch
                {
                    { errorType: enErrorType.conflict } => Conflict(result),
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType: enErrorType.internalServerError } => StatusCode(StatusCodes.Status500InternalServerError, result),
                    _ => BadRequest(result)

                };
            }

            return Ok();
        }

        [HttpGet("{TechnicanID}", Name = "GetTechnicanDetails")]
        [Authorize(Policy = "TechnicanOwnerOrAdmin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<Result<TechnicanDetailsDTO>>> getTechnicanDetails([FromRoute][Range(1, int.MaxValue)] int TechnicanID)
        {
            Result<TechnicanDetailsDTO> result = await _technicanService.getTechnicanDetails(TechnicanID);

            if (!result.isSuccsess)
            {
                return result switch
                {
                    { errorType: enErrorType.notfound } => NotFound(result),
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType: enErrorType.internalServerError } => StatusCode(StatusCodes.Status500InternalServerError, result),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, result)
                };
            }

            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Manager,Employee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<Result<TechniciansListDTO>>> getTechnicans([Range(1, 50)] int pageNumber = 1, [Range(1, 100)] int pageSize = 20, bool? isActive = null, int? serviceTypeID = null)
        {

            Result<TechniciansListDTO> result = await _technicanService.getTechnicans(pageNumber, pageSize, isActive, serviceTypeID);

            if (!result.isSuccsess)
                return StatusCode(StatusCodes.Status500InternalServerError, result);

            return Ok(result);
        }

        [HttpPut("{TechnicanID}")]
        [Authorize(Policy = "TechnicanOwnerOrAdmin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Result>> updatePersonalInfo([FromRoute][Range(1, int.MaxValue)] int TechnicanID, [FromBody] PutpersonalInfoDTO infoDTO)
        {
            Result<int> result1 = await _userService.GetPersonIdForUserInRoleAsync(TechnicanID, enRole.Technican);

            if (!result1.isSuccsess)
                return NotFound("Invalid TechnicanID");

            int? personID = result1?.value;

            Result result = await _personService.updatePersonalInfo(TechnicanID, infoDTO);

            if (!result.isSuccsess) {
                return result switch
                {
                    { errorType: enErrorType.notfound } => NotFound(result),
                    { errorType: enErrorType.conflict } => Conflict(result),
                    { errorType: enErrorType.validation } => Conflict(result),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, result)

                };
            }

            return NoContent();
        }


        [HttpPatch("{TechnicanID}")]
        [Authorize(Policy = "TechnicanOwnerOrAdmin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Result>> partialUpdateTechnicanPersonalInfo([Range(1, int.MaxValue)][FromRoute] int TechnicanID, [FromBody] partialPersonUpdateDTO updateDTO)
        {

            Result<int> result1 = await _userService.GetPersonIdForUserInRoleAsync(TechnicanID, enRole.Technican);

            if (!result1.isSuccsess)
                return NotFound(result1);

            Result result = await _personService.partialUpdatePerson(result1.value, updateDTO);

            if (!result.isSuccsess)
            {
                return result switch
                {
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType: enErrorType.conflict } => Conflict(result),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, result)
                };
            }
            return NoContent();
        }

        [Authorize(Roles = "Manager,Employee")]
        [HttpPatch("Activate/{TechnicanID}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Result>> ActivateTechnican([Range(1, int.MaxValue)] int TechnicanID)
        {
            Result result = await _userService.ActivateUser(TechnicanID, enRole.Technican);

            if (!result.isSuccsess)
                return NotFound(result);

            return NoContent();
        }

        [Authorize(Roles = "Manager,Employee")]
        [HttpPatch("DeActivate/{TechnicanID}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Result>> DeActivateTechnican([Range(1, int.MaxValue)] int TechnicanID)
        {
            Result result = await _userService.DeActivateUser(TechnicanID, enRole.Technican);

            if (!result.isSuccsess)
                return NotFound(result);

            return NoContent();
        }
   
    [HttpPatch("Specializations/{TechnicanID}")]
        [Authorize(Roles = "Manager,Employee")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Result>> updateTechnicanSpecializations
            ([Range(1, int.MaxValue)] int TechnicanID, [MinLength(1, ErrorMessage = "should have Atleast 1 specialization")] List<enSpecializations> specializations)
        {

            Result result = await _technicanService.updateTechnicanSpecializations(TechnicanID, specializations);

            if (!result.isSuccsess)
            {
                return result switch
                {
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType: enErrorType.notfound } => NotFound(result),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, result)
                };
            }

            return NoContent();
        }
    }
}
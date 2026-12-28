using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.TechnicanDTOs;
using ServiceFlow.Application.Services;

namespace ServiceFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechnicanController : ControllerBase
    {
        private readonly TechnicanService _technicanService;
        public TechnicanController(TechnicanService technicanService) { _technicanService = technicanService; }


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

            return Created();
        }

        [HttpGet("{TechnicanID}")]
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
        [Authorize(Roles ="Manager,Employee")]
        public async Task<ActionResult<Result< TechniciansListDTO>>>getTechnicans([Range(1,50)]int pageNumber=1,[Range(1,100)]int pageSize=20,bool? isActive=null,int? serviceTypeID=null)
        {

            Result<TechniciansListDTO>result=await _technicanService.getTechnicans(pageNumber, pageSize, isActive, serviceTypeID);

            if(!result.isSuccsess)
                return StatusCode(StatusCodes.Status500InternalServerError,result);

            return Ok(result);
        }
    }
}

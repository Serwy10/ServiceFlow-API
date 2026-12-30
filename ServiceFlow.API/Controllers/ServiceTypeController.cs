using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.ServiceTypeDTOs;
using ServiceFlow.Application.Services;

namespace ServiceFlow.API.Controllers
{
    public class ServiceTypeController : BaseApiController
    {
        private readonly ServiceTypeService _serviceTypeService;
        public ServiceTypeController(ServiceTypeService service) { _serviceTypeService = service; }

        [HttpPost]
        //[Authorize(Roles = "Manager")]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Result>> createNewService([FromBody] CreateUpdateServiceType createUpdateDTO)
        {
            Result<int> result = await _serviceTypeService.CreateNewService(createUpdateDTO);

            if (!result.isSuccsess)
                return HandleError(result);

            int serviceTypeID = result.value;

            return CreatedAtRoute("GetService", serviceTypeID);


        }


        [HttpPut("{serviceID}")]
        //[Authorize(Roles ="Manager")]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Result>> updateServiceInfo([FromRoute][Range(1, int.MaxValue)] int serviceID, [FromBody] CreateUpdateServiceType serviceTypeDTO)
        {
            Result result = await _serviceTypeService.updateServiceInfo(serviceID, serviceTypeDTO);

            if (!result.isSuccsess)
                return HandleError(result);

            return NoContent();
        }


        [HttpPatch("{serviceID}")]
        //[Authorize(Roles ="Manager")]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Result>> partialUpdateService([FromRoute][Range(1, int.MaxValue)] int serviceID, PartialUpdateServiceType partialUpdateServiceDTO)
        {
            Result result = await _serviceTypeService.PartialUpdateServiceInfo(serviceID, partialUpdateServiceDTO);

            if (!result.isSuccsess)
                return HandleError(result);

            return NoContent();
        }

        [HttpGet("{serviceTypeID}", Name = "GetService")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async  Task<ActionResult<Result<ServiceTypeDTO>>> getServiceInfo([FromRoute][Range(1, int.MaxValue)] int serviceTypeID)
        {
            bool isManager = User.IsInRole("Manager");

            Result result=await _serviceTypeService.getServiceInfo(serviceTypeID, isManager);

            if (!result.isSuccsess)
                return HandleError(result);

            return Ok(result);
        }


        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<List<ServiceTypeDTO>>> GetServicesInfos(bool? isActive)
        {
            bool isManager = User.IsInRole("Manager");

            if(isActive.HasValue && isActive.Value==false)
            {
                if (!isManager)
                    return Forbid();
            }

           List<ServiceTypeDTO>list=  await _serviceTypeService.getServicesInfos(isManager,isActive);

            return Ok(list);

            
        }

        [HttpPatch("Activate/{serviceTypeID}")]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Result>> ActivateService([FromRoute][Range(1,int.MaxValue) ]int serviceTypeID)
        {
            Result result = await _serviceTypeService.ActivateService(serviceTypeID);

            if(!result.isSuccsess)
                return NotFound(result);

            return NoContent();
        }

        [HttpPatch("DeActivate/{serviceTypeID}")]
        [Authorize(Roles ="Manager")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Result>> DeActivateService([FromRoute][Range(1, int.MaxValue)] int serviceTypeID)
        {
            Result result = await _serviceTypeService.DeActivateService(serviceTypeID);

            if (!result.isSuccsess)
                return NotFound(result);

            return NoContent();
        }

    }
}

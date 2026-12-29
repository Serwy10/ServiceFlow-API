using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.DTOs.CustomerDTOs;
using ServiceFlow.Application.DTOs.PersonDTOs;
using ServiceFlow.Application.Services;

namespace ServiceFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class customerController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public customerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpPut("{personID}")]
        [Authorize(Policy = "CustomerOwnerOrAdmin")]
        public async Task<IActionResult> updateCustomerInfo([FromBody] PutpersonalInfoDTO customerDTO)
        {
            HttpContext.Request.RouteValues.TryGetValue("personID", out var personIDHeader);
            if (!int.TryParse(personIDHeader?.ToString(), out int personID))
            {
                return BadRequest("Invalid personID header value.");
            }
            
            Result result = await _customerService.updateCustomerInfo(personID,customerDTO);
            if (!result.isSuccsess)
            {
                return result switch
                {
                    { errorType: enErrorType.conflict } => Conflict(result),
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType: enErrorType.internalServerError } => StatusCode(StatusCodes.Status500InternalServerError, result),
                    { errorType: enErrorType.notfound } => StatusCode(StatusCodes.Status404NotFound, result),
                    _ => BadRequest(result)
                };
            }
            return Ok(result);
        }

        [HttpPost("Offline")]
        [Authorize(Roles = "Manager,Employee")]
        public async Task<IActionResult> createOfflineCustomer([FromBody] createOffCustomerDTO customerDTO)
        {

            Result<int> result = await _customerService.addNewCustomerOffline(customerDTO, encustType.offline);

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
            return CreatedAtRoute("GetCustomer", new { personID = result.value }, result);
        }


        [HttpGet]
        [Authorize(Roles = "Manager,Employee")]

        public async Task<ActionResult<Result<listCustomersSummaryDTO>>> getCustomers([FromQuery][Range(1,int.MaxValue)]int pageNumber=1, [FromQuery][Range(1,100)] int pageSize=20)
        {

            Result<listCustomersSummaryDTO> result = await _customerService.getCustomers(pageNumber,pageSize);

            return result;
        }


        [HttpGet("{personID}",Name = "GetCustomer")]
        [Authorize(Policy = "CustomerOwnerOrAdmin")]
        public async Task<ActionResult<Result<CustomerDetailsDTO>>> getCustomer([FromRoute][Range(1,int.MaxValue)]int personID)
        {

            Result<CustomerDetailsDTO>result= await _customerService.getCustomer(personID);
            if (!result.isSuccsess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpPatch("{personID}")]
        [Authorize(Policy = "CustomerOwnerOrAdmin")]

        public async Task<ActionResult<Result>> partialUpdateCustomer([FromRoute][Range(1,int.MaxValue)]int personID,PatchpersonalInfoDTO infoDTO)
        {
            infoDTO.customerID = personID;
            Result result = await _customerService.partialUpdateCustomer(infoDTO);

            if (!result.isSuccsess)
            {
                return result switch
                {
                    { errorType: enErrorType.conflict } => Conflict(result),
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType : enErrorType.notfound}=>NotFound(result),
                    _ => BadRequest(result)
                };

            }

            return Ok(result);
        }


        [HttpPatch("DeActivate/{customerID}")]
        [Authorize(Roles ="Employee,Manager")]
        public async Task<ActionResult<Result>>DeActivateCustomer([FromRoute][Range(1,int.MaxValue)]int customerID)
        {
            Result result=await _customerService.DeActivateCustomer(customerID);

            if (!result.isSuccsess)
            {
                return result switch
                {
                    { errorType: enErrorType.conflict } => Conflict(result),
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType: enErrorType.notfound } => NotFound(result),
                    _ => BadRequest(result)
                };

            }

            return Ok(result);

        }

    }
}

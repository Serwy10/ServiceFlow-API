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
        private readonly PersonService _personService;

        public customerController(CustomerService customerService, PersonService personService)
        {
            _customerService = customerService;
            _personService = personService;
        }

        [HttpPost("Register")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Result<int>>> Register(createOnlineCustomerDTO customerDTO)
        {


            Result<int> addResult = await _customerService.addNewCustomerOnline(customerDTO, encustType.online);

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


        [HttpPut("{personID}")]
        [Authorize(Policy = "CustomerOwnerOrAdmin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> updateCustomerInfo([FromBody] PutpersonalInfoDTO customerDTO)
        {
            HttpContext.Request.RouteValues.TryGetValue("personID", out var personIDHeader);
            if (!int.TryParse(personIDHeader?.ToString(), out int personID))
            {
                return BadRequest("Invalid personID header value.");
            }
            
            Result result = await _personService.updatePersonalInfo(personID,customerDTO);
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
            return NoContent();
        }

        [HttpPost("Offline")]
        [Authorize(Roles = "Manager,Employee")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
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

        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<Result<listCustomersSummaryDTO>>> getCustomers([FromQuery][Range(1,int.MaxValue)]int pageNumber=1, [FromQuery][Range(1,100)] int pageSize=20)
        {

            Result<listCustomersSummaryDTO> result = await _customerService.getCustomers(pageNumber,pageSize);

            return result;
        }


        [HttpGet("{personID}",Name = "GetCustomer")]
        [Authorize(Policy = "CustomerOwnerOrAdmin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<Result<CustomerDetailsDTO>>> getCustomer([FromRoute][Range(1,int.MaxValue)]int personID)
        {

            Result<CustomerDetailsDTO>result= await _customerService.getCustomer(personID);
            if (!result.isSuccsess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpPatch("{personID}")]
        [Authorize(Policy = "CustomerOwnerOrAdmin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<Result>> partialUpdateCustomer([FromRoute][Range(1,int.MaxValue)]int personID,[FromBody]partialPersonUpdateDTO infoDTO)
        {

            Result result = await _personService.partialUpdatePerson(personID, infoDTO);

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

            return NoContent();
        }


        [HttpPatch("DeActivate/{customerID}")]
        [Authorize(Roles ="Employee,Manager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<Result>>DeActivateCustomer([FromRoute][Range(1,int.MaxValue)]int customerID)
        {
            Result result=await _customerService.DeActivateCustomer(customerID);

            if (!result.isSuccsess)
            {
                return result switch
                {
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType: enErrorType.notfound } => NotFound(result),
                    _ => StatusCode(StatusCodes.Status500InternalServerError,result)
                };

            }

            return Ok(result);

        }


        [HttpPatch("Activate/{customerID}")]
        [Authorize(Roles = "Employee,Manager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<Result>> ActivateCustomer([FromRoute][Range(1, int.MaxValue)] int customerID)
        {
            Result result = await _customerService.ActivateCustomer(customerID);

            if (!result.isSuccsess)
            {
                return result switch
                {
                    { errorType: enErrorType.validation } => BadRequest(result),
                    { errorType: enErrorType.notfound } => NotFound(result),
                    _ => StatusCode(StatusCodes.Status500InternalServerError,result)
                };

            }

            return NoContent();

        }

    }
}

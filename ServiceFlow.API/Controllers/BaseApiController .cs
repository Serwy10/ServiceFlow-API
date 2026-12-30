using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.Common;

namespace ServiceFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected ActionResult HandleError(Result result)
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

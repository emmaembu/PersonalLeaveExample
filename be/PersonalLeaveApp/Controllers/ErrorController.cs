using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PersonalLeaveApp.Controllers
{
    [ApiController]
    [Route("error")]
    public class ErrorController : ControllerBase
    {
        [HttpGet]
        public IActionResult HandleError()
        {
            var context = HttpContext.Features.Get<IExceptionHandlerFeature>();

            var exception = context?.Error;

            return Problem(
                detail: exception?.StackTrace,
                title: exception?.Message,
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}

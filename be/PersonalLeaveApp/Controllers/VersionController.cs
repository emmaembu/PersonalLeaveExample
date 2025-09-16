using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PersonalLeave.Models;
using PersonalLeaveApp.AuthService;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;


namespace PersonalLeaveApp.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class VersionController : ControllerBase
    {

        public VersionController()
        {
        }

        [HttpGet("v1endpoint")]
        public async Task<IActionResult> GetV1()
        {
            await Task.Delay(1);
            return Ok(new { version = "v1" });
        }

        [HttpGet("v2endpoint")]
        [MapToApiVersion("2.0")]
        [Route("new")]
        public async Task<IActionResult> GetV2()
        {
            await Task.Delay(1);
            return Ok(new { version = "v2" });
        }
    }
}

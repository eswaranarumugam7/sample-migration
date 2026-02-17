using Microsoft.AspNetCore.Mvc;

namespace MvcApiDemo.Controllers
{
    [ApiController]
    [Route("api/hello")]
    public class HelloApiController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello from ASP.NET Core API");
        }
    }
}

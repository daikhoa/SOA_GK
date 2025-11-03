using Microsoft.AspNetCore.Mvc;

namespace LibrarySOA.BorrowService.API.Controllers
{
    [ApiController]
    [Route("health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("Healthy");
    }
}

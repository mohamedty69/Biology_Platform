using Microsoft.AspNetCore.Mvc;

namespace Biology_Platform.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        [HttpGet]
        [Route("Display")]
        public IActionResult Display()
        {
            return Ok("Mohamed");
        }

    }
}

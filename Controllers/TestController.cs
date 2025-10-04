using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace AgriBackendClean.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly IConfiguration _config;

        public TestController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet("cles")]
        public IActionResult GetKeys()
        {
            var openAi   = _config["OpenAI:ApiKey"];
            var weather  = _config["OpenWeather:ApiKey"];
            var plantId  = _config["PlantId:ApiKey"];

            return Ok(new {
                OpenAI      = openAi?.Substring(0, 10) + "...",
                OpenWeather = weather?.Substring(0, 10) + "...",
                PlantId     = plantId?.Substring(0, 10) + "..."
            });
        }
    }
}

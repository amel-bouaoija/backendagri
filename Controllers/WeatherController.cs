using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.Extensions.Configuration;

namespace AgriBackendClean.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration      _config;

        public WeatherController(IHttpClientFactory httpClientFactory,
                                 IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config            = config;
        }

        [HttpGet("gabes")]
        public async Task<IActionResult> GetGabesWeather()
        {
            var apiKey = _config["OpenWeather:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                return BadRequest("Clé API OpenWeather manquante.");

            var url    = $"https://api.openweathermap.org/data/2.5/weather?q=Gabes,TN&appid={apiKey}&units=metric";
            var client = _httpClientFactory.CreateClient();
            var resp   = await client.GetAsync(url);

            if (!resp.IsSuccessStatusCode)
            {
                var err = await resp.Content.ReadAsStringAsync();
                return StatusCode((int)resp.StatusCode, $"Erreur météo : {err}");
            }

            var json = await resp.Content.ReadAsStringAsync();
            return Content(json, "application/json");
        }
    }
}

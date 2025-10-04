using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;

namespace AgriBackendClean.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiagnosisController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration      _config;

        public DiagnosisController(IHttpClientFactory httpClientFactory,
                                   IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config            = config;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze([FromForm] IFormFile image)
        {
            var apiKey = _config["PlantId:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                return BadRequest("Clé API PlantId manquante.");

            using var content = new MultipartFormDataContent();
            using var stream  = image.OpenReadStream();
            var imgContent    = new StreamContent(stream);
            imgContent.Headers.ContentType = new MediaTypeHeaderValue(image.ContentType);

            content.Add(imgContent, "images", image.FileName);

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Api-Key", apiKey);

            var resp = await client.PostAsync("https://api.plant.id/v2/identify", content);
            if (!resp.IsSuccessStatusCode)
            {
                var err = await resp.Content.ReadAsStringAsync();
                return StatusCode((int)resp.StatusCode, $"Erreur PlantId : {err}");
            }

            var json = await resp.Content.ReadAsStringAsync();
            return Content(json, "application/json");
        }
    }
}

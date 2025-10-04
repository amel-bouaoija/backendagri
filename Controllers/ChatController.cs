using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace AgriBackendClean.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration      _config;

        public ChatController(IHttpClientFactory httpClientFactory,
                              IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config            = config;
        }

        public class AskRequest
        {
            public string Message { get; set; }
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] AskRequest req)
        {
            var apiKey = _config["OpenAI:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                return BadRequest("Clé API OpenAI manquante.");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var payload = new
            {
                model    = "gpt-3.5-turbo",
                messages = new[] { new { role = "user", content = req.Message } }
            };
            var body    = new StringContent(JsonSerializer.Serialize(payload),
                                           Encoding.UTF8,
                                           "application/json");

            var resp = await client.PostAsync("https://api.openai.com/v1/chat/completions", body);
            if (!resp.IsSuccessStatusCode)
            {
                var err = await resp.Content.ReadAsStringAsync();
                return StatusCode((int)resp.StatusCode, $"Erreur ChatGPT : {err}");
            }

            var json = await resp.Content.ReadAsStringAsync();
            return Content(json, "application/json");
        }
    }
}

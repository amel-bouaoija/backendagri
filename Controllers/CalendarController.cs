using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriBackendClean.Data;
using AgriBackendClean.Models;

namespace AgriBackendClean.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalendarController : ControllerBase
    {
        private readonly AgriAssistantDbContext _context;

        public CalendarController(AgriAssistantDbContext context)
        {
            _context = context;
        }

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok("CalendarController fonctionne !");
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveDate([FromBody] CalendarEntry entry)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.Crop))
            {
                return BadRequest(new { message = "Les données sont invalides." });
            }

            _context.CalendarEntries.Add(entry);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Date enregistrée." });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var entries = await _context.CalendarEntries.ToListAsync();
            return Ok(entries);
        }
    }
}

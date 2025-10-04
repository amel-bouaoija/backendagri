using Microsoft.EntityFrameworkCore;
using AgriBackendClean.Models;

namespace AgriBackendClean.Data
{
    public class AgriAssistantDbContext : DbContext
    {
        public AgriAssistantDbContext(DbContextOptions<AgriAssistantDbContext> options)
            : base(options)
        {
        }

        public DbSet<CalendarEntry> CalendarEntries { get; set; }

        // Tu peux ajouter d'autres DbSet ici plus tard
    }
}

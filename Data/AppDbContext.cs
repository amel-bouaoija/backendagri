using Microsoft.EntityFrameworkCore;
using AgriBackendClean.Models;

namespace AgriBackendClean.Data
{
    public class AppDbContext : DbContext
    {
        // Constructeur utilisé en runtime (via Program.cs)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Constructeur utilisé en design-time (pour les migrations)
        public AppDbContext() : base(new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=AMEL\\SQLEXPRESS;Database=AgriAssistantDb;Trusted_Connection=True;Encrypt=False")
            .Options)
        { }

        public DbSet<User> Users { get; set; }
        public DbSet<PlantingDate> PlantingDates { get; set; }
        public DbSet<DiagnosisResult> DiagnosisResults { get; set; }
        public DbSet<WeatherData> WeatherData { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
    }
}

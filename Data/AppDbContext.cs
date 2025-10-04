using Microsoft.EntityFrameworkCore;
using AgriBackendClean.Models;

namespace AgriBackendClean.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<PlantingDate> PlantingDates { get; set; }
        public DbSet<DiagnosisResult> DiagnosisResults { get; set; }
        public DbSet<WeatherData> WeatherData { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
    }
}

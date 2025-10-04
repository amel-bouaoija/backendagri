using System;

namespace AgriBackendClean.Models
{
    public class PlantingDate
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}

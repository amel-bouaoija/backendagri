using System;

namespace AgriBackendClean.Models
{
    public class CalendarEntry
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Crop { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}

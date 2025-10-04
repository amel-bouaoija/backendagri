using System;

namespace AgriBackendClean.Models
{
    public class WeatherData
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public float Temperature { get; set; }
        public DateTime DateFetched { get; set; }
    }
}

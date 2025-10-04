using System;

namespace AgriBackendClean.Models
{
    public class DiagnosisResult
    {
        public int Id { get; set; }
        public string PlantName { get; set; }
        public string Diagnosis { get; set; }
        public DateTime DateAnalyzed { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}

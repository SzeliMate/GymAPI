using System.ComponentModel.DataAnnotations;

namespace GymApi.Models
{
    public class Lessons
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Trainer { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public int Level { get; set; }
        public DateTime RegTime { get; set; }
    }
}
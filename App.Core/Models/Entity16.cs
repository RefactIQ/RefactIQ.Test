
namespace App.Core.Models
{
    public class Entity16
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-046]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-047]
        public string? Notes { get; set; } // [MISTAKE-048]
    }
}

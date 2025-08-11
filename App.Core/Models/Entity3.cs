
namespace App.Core.Models
{
    public class Entity3
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-007]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-008]
        public string? Notes { get; set; } // [MISTAKE-009]
    }
}

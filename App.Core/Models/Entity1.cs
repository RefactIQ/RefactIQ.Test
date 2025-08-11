
namespace App.Core.Models
{
    public class Entity1
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-001]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-002]
        public string? Notes { get; set; } // [MISTAKE-003]
    }
}

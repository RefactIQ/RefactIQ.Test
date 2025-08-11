
namespace App.Core.Models
{
    public class Entity4
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-010]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-011]
        public string? Notes { get; set; } // [MISTAKE-012]
    }
}

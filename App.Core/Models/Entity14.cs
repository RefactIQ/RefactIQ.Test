
namespace App.Core.Models
{
    public class Entity14
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-040]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-041]
        public string? Notes { get; set; } // [MISTAKE-042]
    }
}

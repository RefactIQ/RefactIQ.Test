
namespace App.Core.Models
{
    public class Entity11
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-031]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-032]
        public string? Notes { get; set; } // [MISTAKE-033]
    }
}

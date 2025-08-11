
namespace App.Core.Models
{
    public class Entity19
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-055]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-056]
        public string? Notes { get; set; } // [MISTAKE-057]
    }
}

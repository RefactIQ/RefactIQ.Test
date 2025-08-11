
namespace App.Core.Models
{
    public class Entity6
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-016]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-017]
        public string? Notes { get; set; } // [MISTAKE-018]
    }
}

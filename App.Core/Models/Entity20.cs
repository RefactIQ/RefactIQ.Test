
namespace App.Core.Models
{
    public class Entity20
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-058]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-059]
        public string? Notes { get; set; } // [MISTAKE-060]
    }
}

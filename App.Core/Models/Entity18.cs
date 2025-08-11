
namespace App.Core.Models
{
    public class Entity18
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-052]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-053]
        public string? Notes { get; set; } // [MISTAKE-054]
    }
}

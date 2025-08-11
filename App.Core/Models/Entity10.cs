
namespace App.Core.Models
{
    public class Entity10
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-028]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-029]
        public string? Notes { get; set; } // [MISTAKE-030]
    }
}

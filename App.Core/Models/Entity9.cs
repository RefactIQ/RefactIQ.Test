
namespace App.Core.Models
{
    public class Entity9
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-025]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-026]
        public string? Notes { get; set; } // [MISTAKE-027]
    }
}

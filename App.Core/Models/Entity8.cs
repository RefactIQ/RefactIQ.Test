
namespace App.Core.Models
{
    public class Entity8
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-022]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-023]
        public string? Notes { get; set; } // [MISTAKE-024]
    }
}

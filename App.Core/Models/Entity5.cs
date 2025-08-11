
namespace App.Core.Models
{
    public class Entity5
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-013]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-014]
        public string? Notes { get; set; } // [MISTAKE-015]
    }
}

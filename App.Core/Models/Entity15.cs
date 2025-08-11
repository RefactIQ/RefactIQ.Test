
namespace App.Core.Models
{
    public class Entity15
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-043]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-044]
        public string? Notes { get; set; } // [MISTAKE-045]
    }
}

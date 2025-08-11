
namespace App.Core.Models
{
    public class Entity12
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-034]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-035]
        public string? Notes { get; set; } // [MISTAKE-036]
    }
}

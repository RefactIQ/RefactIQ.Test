
namespace App.Core.Models
{
    public class Entity13
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-037]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-038]
        public string? Notes { get; set; } // [MISTAKE-039]
    }
}

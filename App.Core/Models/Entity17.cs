
namespace App.Core.Models
{
    public class Entity17
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-049]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-050]
        public string? Notes { get; set; } // [MISTAKE-051]
    }
}

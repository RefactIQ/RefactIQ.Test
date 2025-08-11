
namespace App.Core.Models
{
    public class Entity2
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-004]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-005]
        public string? Notes { get; set; } // [MISTAKE-006]
    }
}

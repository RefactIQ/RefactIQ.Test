
namespace App.Core.Models
{
    public class Entity7
    {
        public int Id { get; set; }
        public string? Name { get; set; } // [MISTAKE-019]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "default"; // [MISTAKE-020]
        public string? Notes { get; set; } // [MISTAKE-021]
    }
}

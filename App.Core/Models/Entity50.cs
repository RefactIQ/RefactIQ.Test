
namespace App.Core.Models
{
    public class Entity50
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = "ok"; 
        public string Notes { get; set; } 
    }
}

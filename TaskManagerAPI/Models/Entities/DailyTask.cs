using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Models.Entities
{
    public class DailyTask
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
        public int Priority { get; set; } = 0;
        public DateTime Deadline { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Models
{
    public class TaskRequest
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string? Description { get; set; }
        
        [MaxLength(10)]
        public string Priority { get; set; } = "Medium";
    }
}

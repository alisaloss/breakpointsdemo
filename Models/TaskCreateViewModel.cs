using System.ComponentModel.DataAnnotations;

namespace TaskTrackerDemo.Models
{
    public class TaskCreateViewModel
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title must be 100 characters or fewer.")]
        public string? Title { get; set; }

        [Range(1, 5, ErrorMessage = "Priority must be between 1 and 5.")]
        public int Priority { get; set; }

        public DateTime? DueDate { get; set; }
    }
}
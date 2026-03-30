using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Api.DTOs
{
    public class UpdateTaskDto
    {
        [Required(ErrorMessage = "Task title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsCompleted { get; set; }
    }
}

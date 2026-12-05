using System.ComponentModel.DataAnnotations;

namespace ECertifyAPI.Application.DTOs
{
    public class CourseDTO
    {
        public Guid CourseId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
    }

    public class CreateCourseDTO
    {
        public Guid CourseId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
    }

    public class UpdateCourseDTO
    {
        public Guid CourseId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
    }

    public class UpdateCourseDescriptionDTO
    {   
        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}

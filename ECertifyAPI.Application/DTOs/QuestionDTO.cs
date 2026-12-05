using System.ComponentModel.DataAnnotations;

namespace ECertifyAPI.Application.DTOs
{
    public class ExamQuestionDTO
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string DifficultyLevel { get; set; } = string.Empty;
        public bool IsCode { get; set; }
        public bool HasMultipleAnswers { get; set; }
        public List<ChoiceDTO> Choices { get; set; } = new();
    }

    public class QuestionDTO
    {
        public Guid QuestionId { get; set; }
        public Guid CourseId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string DifficultyLevel { get; set; } = string.Empty;
        public bool IsCode { get; set; }
        public bool HasMultipleAnswers { get; set; }
        public List<ChoiceDTO> Choices { get; set; } = new();
        //public bool IsUpdate { get; set; } = false;
    }

    public class UserExamQuestionDTO
    {
        public bool IsCorrect { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string DifficultyLevel { get; set; } = string.Empty;
    }

    public class CreateQuestionDTO
    {
        [Required]
        public Guid CourseId { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "Question text cannot exceed 500 characters.")]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
        [StringLength(20, ErrorMessage = "Difficulty level cannot exceed 20 characters.")]
        public string DifficultyLevel { get; set; } = string.Empty;

        public bool IsCode { get; set; }
        public bool HasMultipleAnswers { get; set; }
        public List<ChoiceDTO> Choices { get; set; } = new();

    }

    public class UpdateQuestionDTO
    {
        [Required]
        public Guid CourseId { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "Question text cannot exceed 500 characters.")]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
        [StringLength(20, ErrorMessage = "Difficulty level cannot exceed 20 characters.")]
        public string DifficultyLevel { get; set; } = string.Empty;

        public bool IsCode { get; set; }
        public bool HasMultipleAnswers { get; set; }
        public List<ChoiceDTO> Choices { get; set; } = new();

    }
}

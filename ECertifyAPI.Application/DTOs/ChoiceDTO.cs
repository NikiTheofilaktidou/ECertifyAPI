using System.ComponentModel.DataAnnotations;

namespace ECertifyAPI.Application.DTOs
{
    public class ChoiceDTO
    {
        public Guid? ChoiceId { get; set; }
        public Guid QuestionId { get; set; }
        public string ChoiceText { get; set; } = string.Empty;
        public bool IsCode { get; set; }
        public bool IsCorrect { get; set; }
    }

    public class CreateChoiceDTO
    {
        //public Guid ChoiceId { get; set; }
        [Required]
        public Guid QuestionId { get; set; }

        [Required]
        [StringLength(200, ErrorMessage = "Choice text cannot exceed 200 characters.")]
        public string ChoiceText { get; set; } = string.Empty;

        public bool IsCode { get; set; }
        public bool IsCorrect { get; set; }
    }

    public class UpdateChoiceDTO : UpdateUserChoiceDTO
    {
        [Required]
        public Guid QuestionId { get; set; }

        [Required]
        [StringLength(200, ErrorMessage = "Choice text cannot exceed 200 characters.")]
        public string ChoiceText { get; set; } = string.Empty;

        public bool IsCode { get; set; }
    }

    public class UpdateUserChoiceDTO
    {
        public Guid ChoiceId { get; set; }
        public bool IsCorrect { get; set; }
    }
}

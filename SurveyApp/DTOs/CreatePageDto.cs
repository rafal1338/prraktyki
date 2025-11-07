using System.ComponentModel.DataAnnotations;

namespace SurveyApp.DTOs
{
    public class CreatePageDto
    {
        [Required(ErrorMessage = "Tytuł strony jest wymagany.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Tytuł musi mieć od 3 do 200 znaków.")]
        public string Title { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Strona musi zawierać co najmniej jedno pytanie.")]
        public ICollection<CreateQuestionDto> Questions { get; set; }
    }
}
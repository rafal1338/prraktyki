using System.ComponentModel.DataAnnotations;

namespace SurveyApp.DTOs
{
    public class CreateSurveyDto
    {
        [Required(ErrorMessage = "Tytuł ankiety jest wymagany.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Tytuł musi mieć od 3 do 200 znaków.")]
        public string Title { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Ankieta musi zawierać co najmniej jedną stronę.")]
        public ICollection<CreatePageDto> Pages { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;
using SurveyApp.Models;

namespace SurveyApp.DTOs
{
    public class CreateQuestionDto
    {
        [Required(ErrorMessage = "Treść pytania jest wymagana.")]
        [StringLength(500, MinimumLength = 3, ErrorMessage = "Treść musi mieć od 3 do 500 znaków.")]
        public string Text { get; set; }

        [Required(ErrorMessage = "Typ pytania jest wymagany.")]
        public QuestionType Type { get; set; }
    }
}
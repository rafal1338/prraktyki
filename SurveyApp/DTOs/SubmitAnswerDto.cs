using System.ComponentModel.DataAnnotations;

namespace SurveyApp.DTOs
{
    public class SubmitAnswerDto
    {
        [Required]
        public int QuestionId { get; set; }

        [Required(ErrorMessage = "Odpowiedź jest wymagana.")]
        [StringLength(250, ErrorMessage = "Odpowiedź nie może przekraczać 250 znaków.")]
        public string Value { get; set; }
    }
}
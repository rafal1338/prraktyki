using SurveyApp.Models;

namespace SurveyApp.DTOs
{
    public class ResultDto
    {
        public int AnswerId { get; set; }
        public string Value { get; set; }
        
        // Kontekst pytania
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public QuestionType QuestionType { get; set; }
        
        // Kontekst strony
        public int PageId { get; set; }
        public string PageTitle { get; set; }
    }
}
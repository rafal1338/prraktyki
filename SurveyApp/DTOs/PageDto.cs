namespace SurveyApp.DTOs
{
    public class PageDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public ICollection<QuestionDto> Questions { get; set; }
    }
}
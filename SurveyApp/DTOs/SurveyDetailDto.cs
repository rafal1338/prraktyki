namespace SurveyApp.DTOs
{
    public class SurveyDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public ICollection<PageDto> Pages { get; set; }
    }
}
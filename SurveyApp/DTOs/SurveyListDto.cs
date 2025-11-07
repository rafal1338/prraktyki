namespace SurveyApp.DTOs
{
    public class SurveyListDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public IEnumerable<PageDto> Pages { get; set; }
    }
}
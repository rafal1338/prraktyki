namespace SurveyApp.Models
{
    public class Page
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int SurveyId { get; set; }
        public Survey Survey { get; set; }
        public ICollection<Question> Questions { get; set; }
    }
}

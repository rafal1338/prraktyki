namespace SurveyApp.Models
{
    public class Survey
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public ICollection<Page> Pages { get; set; }
    }
}

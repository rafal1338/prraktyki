namespace SurveyApp.Models
{
    public enum QuestionType { Text, Number, Boolean }

    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public QuestionType Type { get; set; }
        public int PageId { get; set; }
        public Page Page { get; set; }
    }
}

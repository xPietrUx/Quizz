namespace WpfApp1.Model.QuestionForm
{
    // Formuła pytań w quizzie
    public class QuestionForm
    {
        public string Description { get; set; }
        public string Answer { get; set; }
        public List<QuestionSelection> Options { get; set; }

        public QuestionForm(string Description, string Answer, List<QuestionSelection> Options)
        {
            this.Description = Description;
            this.Answer = Answer;
            this.Options = Options;
        }
    }
}

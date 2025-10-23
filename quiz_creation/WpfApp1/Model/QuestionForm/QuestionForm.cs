namespace WpfApp1.Model.QuestionForm
{
    // Formuła pytań w quizzie
    public class QuestionForm
    {
        public string Description { get; set; }
        public List<QuestionSelection> Options { get; set; }

        public QuestionForm(string Description, List<QuestionSelection> Options)
        {
            this.Description = Description;
            this.Options = Options;
        }
    }
}

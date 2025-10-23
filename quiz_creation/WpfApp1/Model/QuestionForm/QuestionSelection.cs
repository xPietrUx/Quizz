namespace WpfApp1.Model.QuestionForm
{
    public class QuestionSelection
    {
        // Dane pytanie w quizzie
        public char Letter { get; set; }
        public string? Content { get; set; }

        public bool Correct { get; set; }

        public QuestionSelection(char Letter, string Content, bool Correct)
        {
            this.Letter = Letter;
            this.Content = Content;
            this.Correct = Correct;
        }
    }
}

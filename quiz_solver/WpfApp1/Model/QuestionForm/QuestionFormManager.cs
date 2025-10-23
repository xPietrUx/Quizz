using System.Collections.ObjectModel;

namespace WpfApp1.Model.QuestionForm
{
    // Lista dla QuestionForm (lista dla pytań) 
    public class QuestionFormManager
    {
        public static ObservableCollection<QuestionForm> _DatabaseQuestionForms = new ObservableCollection<QuestionForm>();
        public static ObservableCollection<QuestionForm> GetQuestions()
        {
            return _DatabaseQuestionForms;
        }
        public static void AddQuestion(QuestionForm question)
        {
            _DatabaseQuestionForms.Add(question);
        }

    }
}

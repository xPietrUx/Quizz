namespace WpfApp1.ViewModel.CommandLogic
{
    public static class EditQuestionLogic
    {
        public static void Execute(QuestionFromViewModel viewModel, object? parameter)
        {
            // Wczytanie danych obiektu do input'ów
            if (viewModel.SelectedQuestion != null)
            {
                viewModel.QuestionDescription = viewModel.SelectedQuestion.Description;
                viewModel.AnswearA = viewModel.SelectedQuestion.Options[0].Content;
                viewModel.AnswearB = viewModel.SelectedQuestion.Options[1].Content;
                viewModel.AnswearC = viewModel.SelectedQuestion.Options[2].Content;
                viewModel.AnswearD = viewModel.SelectedQuestion.Options[3].Content;
                //viewModel.CorrectAnswear = viewModel.SelectedQuestion.CorrectAnswer.ToString();
                viewModel.IsAnswearA = viewModel.SelectedQuestion.Options[0].Correct;
                viewModel.IsAnswearB = viewModel.SelectedQuestion.Options[1].Correct;
                viewModel.IsAnswearC = viewModel.SelectedQuestion.Options[2].Correct;
                viewModel.IsAnswearD = viewModel.SelectedQuestion.Options[3].Correct;

                viewModel.QuestionForms.Remove(viewModel.SelectedQuestion);
            }
        }

        public static bool CanExecute(QuestionFromViewModel viewModel, object? parameter)
        {
            return viewModel.SelectedQuestion != null;
        }
    }
}

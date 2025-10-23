

namespace WpfApp1.ViewModel.CommandLogic
{
    public static class DeleteQuestionLogic
    {
        public static void Execute(QuestionFromViewModel viewModel, object? prameter)
        {
            if (viewModel.SelectedQuestion != null)
            {
                viewModel.QuestionForms.Remove(viewModel.SelectedQuestion);
                viewModel.SelectedQuestion = null;
            }

        }
        public static bool CanExecute(QuestionFromViewModel viewModel, object? prameter)
        {
            return viewModel.SelectedQuestion != null;
        }
    }
}

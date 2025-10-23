using WpfApp1.Model.QuestionForm;

namespace WpfApp1.ViewModel.CommandLogic
{
    public static class AddQuestionLogic
    {
        public static void Execute(QuestionFromViewModel viewModel, object? parameter)
        {
            // Lista pytań dla pytania <-  >:(
            List<QuestionSelection> optionsToChoose = new List<QuestionSelection>
            {
                new QuestionSelection('A', viewModel.AnswearA, viewModel.IsAnswearA),
                new QuestionSelection('B', viewModel.AnswearB, viewModel.IsAnswearB),
                new QuestionSelection('C', viewModel.AnswearC, viewModel.IsAnswearC),
                new QuestionSelection('D', viewModel.AnswearD, viewModel.IsAnswearD)
            };


            // Cała formułka pytania
            QuestionForm newQuestion = new QuestionForm(
                viewModel.QuestionDescription,
                optionsToChoose
            );

            // Dodanie pytania
            viewModel.QuestionForms.Add(newQuestion);

            // Czyszczenie 🧹
            viewModel.QuestionDescription = string.Empty;
            viewModel.AnswearA = string.Empty;
            viewModel.AnswearB = string.Empty;
            viewModel.AnswearC = string.Empty;
            viewModel.AnswearD = string.Empty;
            viewModel.IsAnswearA = false;
            viewModel.IsAnswearB = false;
            viewModel.IsAnswearC = false;
            viewModel.IsAnswearD = false;

        }

        public static bool CanExecute(QuestionFromViewModel viewModel, object? parameter)
        {
            return !string.IsNullOrWhiteSpace(viewModel.QuestionDescription) &&
                   !string.IsNullOrWhiteSpace(viewModel.AnswearA) &&
                   !string.IsNullOrWhiteSpace(viewModel.AnswearB) &&
                   !string.IsNullOrWhiteSpace(viewModel.AnswearC) &&
                   !string.IsNullOrWhiteSpace(viewModel.AnswearD) &&
                   viewModel.IsAnswearA != false ||
                   viewModel.IsAnswearB != false ||
                   viewModel.IsAnswearC != false ||
                   viewModel.IsAnswearD != false;
        }
    }
}

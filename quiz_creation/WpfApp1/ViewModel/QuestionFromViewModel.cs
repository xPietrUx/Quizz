using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using WpfApp1.Model.QuestionForm;
using WpfApp1.ViewModel.CommandLogic;
using WpfApp1.ViewModel.Commands;

namespace WpfApp1.ViewModel
{
    public class QuestionFromViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // Wskazanie formatu listy
        public ObservableCollection<QuestionForm> QuestionForms { get; set; }
        // -----------------------

        // Pobranie danych z UI
        private string _questionDescription;
        public string QuestionDescription
        {
            get => _questionDescription;
            set
            {
                if (_questionDescription != value)
                {
                    _questionDescription = value;
                    OnPropertyChanged(nameof(QuestionDescription));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private string _answearA;
        public string AnswearA
        {
            get => _answearA;
            set
            {
                if (_answearA != value)
                {
                    _answearA = value;
                    OnPropertyChanged(nameof(AnswearA));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        private string _answearB;
        public string AnswearB
        {
            get => _answearB;
            set
            {
                if (_answearB != value)
                {
                    _answearB = value;
                    OnPropertyChanged(nameof(AnswearB));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        private string _answearC;
        public string AnswearC
        {
            get => _answearC;
            set
            {
                if (_answearC != value)
                {
                    _answearC = value;
                    OnPropertyChanged(nameof(AnswearC));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        private string _answearD;
        public string AnswearD
        {
            get => _answearD;
            set
            {
                if (_answearD != value)
                {
                    _answearD = value;
                    OnPropertyChanged(nameof(AnswearD));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private bool _isAnswearA;
        public bool IsAnswearA
        {
            get => _isAnswearA;
            set
            {
                if (_isAnswearA != value)
                {
                    _isAnswearA = value;
                    OnPropertyChanged(nameof(IsAnswearA));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private bool _isAnswearB;
        public bool IsAnswearB
        {
            get => _isAnswearB;
            set
            {
                if (_isAnswearB != value)
                {
                    _isAnswearB = value;
                    OnPropertyChanged(nameof(IsAnswearB));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private bool _isAnswearC;
        public bool IsAnswearC
        {
            get => _isAnswearC;
            set
            {
                if (_isAnswearC != value)
                {
                    _isAnswearC = value;
                    OnPropertyChanged(nameof(IsAnswearC));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private bool _isAnswearD;
        public bool IsAnswearD
        {
            get => _isAnswearD;
            set
            {
                if (_isAnswearD != value)
                {
                    _isAnswearD = value;
                    OnPropertyChanged(nameof(IsAnswearD));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        //private string _correctAnswear;
        //public string CorrectAnswear
        //{
        //    get => _correctAnswear;
        //    set
        //    {
        //        if (_correctAnswear != value)
        //        {
        //            _correctAnswear = value;
        //            OnPropertyChanged(nameof(CorrectAnswear));
        //            CommandManager.InvalidateRequerySuggested();
        //        }
        //    }
        //}
        private QuestionForm _selectedQuestion;
        public QuestionForm SelectedQuestion
        {
            get => _selectedQuestion;
            set
            {
                if (value != _selectedQuestion)
                {
                    _selectedQuestion = value;
                    OnPropertyChanged(nameof(SelectedQuestion));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
        // -----------------------

        // Polecenia z bindingów (btnów)
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand LoadCommand { get; }
        // -----------------------

        // Konstruktor
        public QuestionFromViewModel()
        {
            // Inicjalizacja zmiennych
            _questionDescription = string.Empty;
            _answearA = string.Empty;
            _answearB = string.Empty;
            _answearC = string.Empty;
            _answearD = string.Empty;
            //_correctAnswear = string.Empty;
            _isAnswearA = false;
            _isAnswearB = false;
            _isAnswearC = false;
            _isAnswearD = false;
            _selectedQuestion = null;

            QuestionForms = QuestionFormManager.GetQuestions();

            // Obsługa każdego przycisku
            AddCommand = new RelayCommand(
                parameter => AddQuestionLogic.Execute(this, parameter),
                parameter => AddQuestionLogic.CanExecute(this, parameter));

            DeleteCommand = new RelayCommand(
                parameter => DeleteQuestionLogic.Execute(this, parameter),
                parameter => DeleteQuestionLogic.CanExecute(this, parameter));

            EditCommand = new RelayCommand(
                parameter => EditQuestionLogic.Execute(this, parameter),
                parameter => EditQuestionLogic.CanExecute(this, parameter));

            SaveCommand = new RelayCommand(
                parameter => SaveQuestionLogic.Execute(this, parameter),
                parameter => SaveQuestionLogic.CanExecute(this, parameter));

            LoadCommand = new RelayCommand(
                parameter => LoadQuestionLogic.Execute(this, parameter),
                parameter => LoadQuestionLogic.CanExecute(this, parameter));
        }
        // -----------------------

        // Trigger/Listner na zmiany
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        // -----------------------

    }
}

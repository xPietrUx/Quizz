using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using WpfApp1.Model.QuestionForm;
using WpfApp1.ViewModel.Commands;
using WpfApp1.ViewModel.CommandLogic;
using GalaSoft.MvvmLight.Messaging;

namespace WpfApp1.ViewModel
{
    internal class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<QuestionForm> QuestionForms { get; set; }
        

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        string FilePath;
        List<QuestionForm> Questions;
     
        int QuestionNumber;
        int Score;

        private string _Question;

        public string Question
        {
            get { return _Question; }
            set { _Question = value; OnPropertyChanged(nameof(Question)); }
        }

        private string _Option1;

        public string Option1
        {
            get { return _Option1; }
            set { _Option1 = value; OnPropertyChanged(nameof(Option1)); }
        }

        private string _Option2;

        public string Option2
        {
            get { return _Option2; }
            set { _Option2 = value; OnPropertyChanged(nameof(Option2)); }
        }

        private string _Option3;

        public string Option3
        {
            get { return _Option3; }
            set { _Option3 = value; OnPropertyChanged(nameof(Option3)); }
        }

        private string _Option4;

        public string Option4
        {
            get { return _Option4; }
            set { _Option4 = value; OnPropertyChanged(nameof(Option4)); }
        }

        private bool _AnswerButtonEnabled;

        public bool AnswerButtonEnabled
        {
            get { return _AnswerButtonEnabled; }
            set { _AnswerButtonEnabled = value; OnPropertyChanged(nameof(AnswerButtonEnabled)); }
        }

        private string _Button1Selected;

        public string Button1Selected
        {
            get { return _Button1Selected; }
            set { _Button1Selected = value; OnPropertyChanged(nameof(Button1Selected)); }
        }

        private string _Button2Selected;

        public string Button2Selected
        {
            get { return _Button2Selected; }
            set { _Button2Selected = value; OnPropertyChanged(nameof(Button2Selected)); }
        }

        private string _Button3Selected;

        public string Button3Selected
        {
            get { return _Button3Selected; }
            set { _Button3Selected = value; OnPropertyChanged(nameof(Button3Selected)); }
        }

        private string _Button4Selected;

        public string Button4Selected
        {
            get { return _Button4Selected; }
            set { _Button4Selected = value; OnPropertyChanged(nameof(Button4Selected)); }
        }

        private string _QuestionNumberString;

        public string QuestionNumberString
        {
            get { return _QuestionNumberString; }
            set { _QuestionNumberString = value; OnPropertyChanged(nameof(QuestionNumberString)); }
        }

        private string _ScoreString;

        public string ScoreString
        {
            get { return _ScoreString; }
            set { _ScoreString = value; OnPropertyChanged(nameof(ScoreString)); }
        }

        private ButtonPressed _buttonPressed;

        public ButtonPressed buttonPressed
        {
            get { return _buttonPressed; }
            set { _buttonPressed = value; }
        }

        private bool _IsEndEnabled = true;

        public bool IsEndEnabled
        {
            get => _IsEndEnabled;
            set
            {
                _IsEndEnabled = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEndButtonEnabled)); // ← aktualizuje zależną właściwość
            }
        }

        private bool _IsQuizLoaded;

        public bool IsQuizLoaded
        {
            get => _IsQuizLoaded;
            set
            {
                _IsQuizLoaded = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEndButtonEnabled)); // ← aktualizuje zależną właściwość
            }
        }

        // Nowa właściwość połączona:
        public bool IsEndButtonEnabled => IsQuizLoaded && IsEndEnabled;

        private void StartQuiz()
        {
            Score = 0;
            ScoreString = Score.ToString();
            QuestionNumber = 0;

            AnswerButtonEnabled = false;

            Button1Selected = "LightPink";
            Button2Selected = "LightPink";
            Button3Selected = "LightPink";
            Button4Selected = "LightPink";

            QuestionForms.Clear();
            QuestionNumberString = "Pytanie nr " + (QuestionNumber + 1).ToString();           

            GetNextQuestion();
            GetNextOptions();

            IsEndEnabled = true;
        }



        public MainViewModel()
        {
            QuestionForms = QuestionFormManager.GetQuestions();
            Questions = new List<QuestionForm>();

            buttonPressed = new ButtonPressed(this);
        }

        bool IsAnswerCorrect()
        {
            List<QuestionSelection> options = Questions[QuestionNumber].Options;
            // Sprawdzam odpowidzi

            List<string> answers = new List<string>() { };
            if (Button1Selected == "Cyan")
            {
                answers.Add(Questions[QuestionNumber].Options[0].Content);
            }
            if (Button2Selected == "Cyan")
            {
                answers.Add(Questions[QuestionNumber].Options[1].Content);
            }
            if (Button3Selected == "Cyan")
            {
                answers.Add(Questions[QuestionNumber].Options[2].Content);
            }
            if (Button4Selected == "Cyan")
            {
                answers.Add(Questions[QuestionNumber].Options[3].Content);
            }
            Questions[QuestionNumber].Answer = String.Join(", ", answers.ToArray());

            var index = 0;
            foreach (var option in options)      
            {
                index++;

                if ((index == 1) && option.Correct && (Button1Selected != "Cyan"))
                {
                    return false;
                }
                else if ((index == 2) && option.Correct && (Button2Selected != "Cyan"))
                {
                    return false;
                }
                else if ((index == 3) && option.Correct && (Button3Selected != "Cyan"))
                {
                    return false;
                }
                else if ((index == 4) && option.Correct && (Button4Selected != "Cyan"))
                {
                    return false;
                }
                if ((index == 1) && !option.Correct && (Button1Selected != "LightPink"))
                {
                    return false;
                }
                else if ((index == 2) && !option.Correct && (Button2Selected != "LightPink"))
                {
                    return false;
                }
                else if ((index == 3) && !option.Correct && (Button3Selected != "LightPink"))
                {
                    return false;
                }
                else if ((index == 4) && !option.Correct && (Button4Selected != "LightPink"))
                {
                    return false;
                }
            }
            return true;
        }

        void GameEnd()
        {
            string time = App.Current.Windows
                .OfType<MainWindow>()
                .FirstOrDefault()?.TimerLabel.Content?.ToString() ?? "00:00";

            string message = $"Poprawne odpowiedzi: {Score} z {Questions.Count}\nCzas: {time}";
            if (Score == Questions.Count)
            {
                message = "Gratulacje, quiz został rozwiązany poprawnie!\n\n" + message;
            }
            else
            {
                message = "Niestety, tym razem się nie udało.\n\n" + message;
            }

            IsEndEnabled = false;

            MessageBox.Show(message, "Wynik quizu", MessageBoxButton.OK, MessageBoxImage.Information);
        }


        void GetNextQuestion()
        {
            Question = Questions[QuestionNumber].Description;
        }

        void GetNextOptions()
        {
            List<QuestionSelection> options = Questions[QuestionNumber].Options;
         
            Option1 = options[0].Content;
            Option2 = options[1].Content;
            Option3 = options[2].Content;
            Option4 = options[3].Content;
        }

        public void CheckPressedButton(string pressedButton)
        {
            switch (pressedButton)
            {
                case "Button1":
                    Button1Selected = Button1Selected == "LightPink" ? "Cyan" : "LightPink";   
                    AnswerButtonEnabled = true;
                    break;

                case "Button2":
                    Button2Selected = Button2Selected == "LightPink" ? "Cyan" : "LightPink";
                    AnswerButtonEnabled = true;
                    break;

                case "Button3":
                    Button3Selected = Button3Selected == "LightPink" ? "Cyan" : "LightPink";
                    AnswerButtonEnabled = true;
                    break;

                case "Button4":
                    Button4Selected = Button4Selected == "LightPink" ? "Cyan" : "LightPink";
                    AnswerButtonEnabled = true;
                    break;

                case "LoadFile":
                    Questions = new List<QuestionForm>();

                    var loadedQuestions = LoadQuestionLogic.LoadFile();
                    if (loadedQuestions != null)
                    {
                        Questions.Clear();
                        foreach (var question in loadedQuestions)
                        {
                            Questions.Add(question);
                        }
                        IsQuizLoaded = true;
                        StartQuiz();
                        Messenger.Default.Send("Start", "StartTimer");
                    }
                    else
                    {
                        MessageBox.Show("Nie udało się załadować pytań.");
                    }

                    break;

                case "AnswerButton":

                    if (IsAnswerCorrect())
                    {
                        Score++;
                    }
                    QuestionForms.Add(Questions[QuestionNumber]);

                    ScoreString = Score.ToString();

                    
                    if (QuestionNumber >= (Questions.Count - 1))
                    {
                        Messenger.Default.Send("Stop", "StopTimer");
                        GameEnd();   
                    }
                    else                    {
                        QuestionNumber++;
                        GetNextQuestion();
                        GetNextOptions();
                    }

                    QuestionNumberString = "Pytanie nr " + (QuestionNumber + 1).ToString();

                    Button1Selected = "LightPink";
                    Button2Selected = "LightPink";
                    Button3Selected = "LightPink";
                    Button4Selected = "LightPink";

                    AnswerButtonEnabled = false;

                    break;

                case "StartQuiz":
                    StartQuiz();
                    Messenger.Default.Send("Start", "StartTimer");
                    IsEndEnabled = true;
                    break;

                case "EndQuiz":
                    Messenger.Default.Send("Stop", "StopTimer");
                    GameEnd();
                    IsEndEnabled = false;
                    break;
            }
        }
    }
}

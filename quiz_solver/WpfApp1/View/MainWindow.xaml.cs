using GalaSoft.MvvmLight.Messaging;
using System.Windows;
using WpfApp1.ViewModel;
using System.Windows.Threading;


namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.DataContext = new MainViewModel();          

            InitializeComponent();
        }

        private DispatcherTimer dt;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dt = new DispatcherTimer();
            dt.Interval = TimeSpan.FromSeconds(1);
            dt.Tick += Dt_Ticker;

            Messenger.Default.Register<string>(this, "StartTimer", StartTimer);
            Messenger.Default.Register<string>(this, "StopTimer", StopTimer);

            TimerLabel.Content = "00:00";
        }

        private int increment = 0;
        private void Dt_Ticker(object? sender, EventArgs e)
        {
            increment++;
            int minutes = increment / 60;
            int seconds = increment % 60;
            TimerLabel.Content = $"{minutes:D2}:{seconds:D2}";
        }
        private void StartTimer(string message)
        {
            if (message == "Start")
            {
                increment = 0;
                TimerLabel.Content = "00:00";
                dt.Start();
            }
        }

        private void StopTimer(string message)
        {
            if (message == "Stop")
            {
                dt.Stop();
            }
        }

    }
}
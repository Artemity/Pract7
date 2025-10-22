namespace Pract7
{
    public partial class MainPage : ContentPage
    {
        IDispatcherTimer _timer;
        DateTime _setDate;
        string _message;

        public MainPage()
        {
            InitializeComponent();
            InitializeTimer();
        }

        private void InitializeTimer()
        {
            _timer = Application.Current.Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
        }

        private void OnSetReminderClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                DisplayAlert("Ошибка", "Введите текст напоминания", "OK");
                return;
            }

            _setDate = dpDate.Date + tpTime.Time;
            _message = txtMessage.Text + "\n" + _setDate.ToString("dd.MM.yyyy HH:mm");

            _timer.Start();
            DisplayAlert("Успех", "Напоминание установлено", "OK");
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_setDate <= DateTime.Now)
            {
                DisplayAlert("Напоминание", _message, "OK");
                _timer.Stop();
            }
        }
    }
}

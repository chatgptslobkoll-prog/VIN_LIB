using System;
using System.Windows;
using System.Windows.Threading;

namespace TrafficPoliceAppWPF
{
    public partial class LoginWindow : Window
    {
        private DispatcherTimer blockTimer;
        private int blockSecondsLeft;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = txtLogin.Text.Trim();
                string password = txtPassword.Password;

                if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
                {
                    txtMessage.Text = "Введите логин и пароль";
                    return;
                }

                if (AuthService.CheckLogin(login, password))
                {
                    var mainWindow = new MainWindow();
                    mainWindow.SetUserInfo(AuthService.GetCurrentUser());
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    txtMessage.Text = "Неверный логин или пароль";
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
                if (ex.Message.Contains("блокировка"))
                {
                    btnLogin.IsEnabled = false;
                    blockSecondsLeft = 60;

                    blockTimer = new DispatcherTimer();
                    blockTimer.Interval = TimeSpan.FromSeconds(1);
                    blockTimer.Tick += (s, args) =>
                    {
                        blockSecondsLeft--;
                        txtMessage.Text = $"Блокировка: {blockSecondsLeft} сек.";

                        if (blockSecondsLeft <= 0)
                        {
                            blockTimer.Stop();
                            btnLogin.IsEnabled = true;
                            txtMessage.Text = "";
                        }
                    };
                    blockTimer.Start();
                }
            }
        }
    }
}
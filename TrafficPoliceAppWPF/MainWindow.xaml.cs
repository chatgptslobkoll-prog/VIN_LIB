using System;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Win32;

namespace TrafficPoliceAppWPF
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => txtTime.Text = DateTime.Now.ToString("HH:mm:ss");
            timer.Start();

            // По умолчанию открываем страницу водителей
            MainFrame.Navigate(new DriversPage());
        }

        public void SetUserInfo(UserModel user)
        {
            if (user != null)
                txtInspector.Text = user.FullName;
        }

        // Навигационные методы
        private void menuDrivers_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DriversPage());
            txtStatus.Text = "Водители";
        }

        private void menuLicenses_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LicensesPage());
            txtStatus.Text = "Водительские удостоверения";
        }

        private void menuFines_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new FinesPage());
            txtStatus.Text = "Штрафы";
        }

        private void menuRegions_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new RegionsPage());
            txtStatus.Text = "Регионы";
        }

        private void menuStatistics_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new StatisticsPage());
            txtStatus.Text = "Статистика";
        }

        private void menuAPI_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new APIPage());
            txtStatus.Text = "API";
        }

        private void menuCompanies_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CompaniesPage());
            txtStatus.Text = "Компании";
        }

        private void menuJobTitles_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new JobTitlesPage());
            txtStatus.Text = "Должности";
        }

        // Отчеты
        private void menuIssuedReport_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new StatisticsPage());
            txtStatus.Text = "Отчет по выданным ВУ";

            // Переключение на вкладку выданных ВУ
            // В реальном проекте можно передать параметр через Navigate
        }

        private void menuSeizedReport_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new StatisticsPage());
            txtStatus.Text = "Отчет по изъятым ВУ";
        }

        private void menuExpiredReport_Click(object sender, RoutedEventArgs e)
        {
            // Страница просроченных ВУ (можно создать отдельно)
            MessageBox.Show("Функционал в разработке");
        }

        // Импорт/Экспорт
        private void menuImport_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel files (*.xlsx;*.xls)|*.xlsx;*.xls|All files (*.*)|*.*",
                Title = "Выберите файл для импорта"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                var result = MessageBox.Show(
                    "Импорт данных может занять некоторое время. Продолжить?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        MessageBox.Show("Импорт будет потом", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при импорте: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void menuExport_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx",
                FileName = $"export_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                MessageBox.Show("Экспорт данных будет реализован позже", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Выход
        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                AuthService.Logout();
                new LoginWindow().Show();
                this.Close();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            timer?.Stop();
            base.OnClosed(e);
        }
    }
}
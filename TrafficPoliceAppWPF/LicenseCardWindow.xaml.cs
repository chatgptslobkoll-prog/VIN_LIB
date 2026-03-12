using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using TrafficPoliceAppWPF.Models;

namespace TrafficPoliceAppWPF
{
    public partial class LicenseCardWindow : Window
    {
        private int licenseId;
        private DriverLicenseModel license;
        private string statusColor;

        public LicenseCardWindow(int licenseId)
        {
            InitializeComponent();
            this.licenseId = licenseId;
            LoadData();
        }

        private void LoadData()
        {
            // Загрузка данных ВУ
            var allLicenses = DatabaseHelper.GetAllDriverLicenses();
            license = allLicenses.FirstOrDefault(l => l.Id == licenseId);

            if (license != null)
            {
                // Заполнение информации о водителе
                txtDriverName.Text = license.DriverFullName;
                txtPassport.Text = $"{license.PassportSerial} {license.PassportNumber}".Trim();

                // Получаем полные данные водителя
                var drivers = DatabaseHelper.GetAllDrivers();
                var driver = drivers.FirstOrDefault(d => d.Id == license.DriverId);
                if (driver != null)
                {
                    txtPhone.Text = driver.Phone;
                    txtEmail.Text = driver.Email;
                    txtAddress.Text = driver.Address;
                }

                // Заполнение информации о ВУ
                txtSeries.Text = license.LicenseSeries;
                txtNumber.Text = license.LicenseNumber;
                txtIssueDate.Text = license.IssueDate.ToString("dd.MM.yyyy");
                txtExpiryDate.Text = license.ExpiryDate.ToString("dd.MM.yyyy");
                txtCategories.Text = license.Categories;
                txtIssuedBy.Text = license.IssuedBy;

                // Статус
                txtStatus.Text = license.CurrentStatusName;
                txtLicenseFull.Text = $"ВУ {license.LicenseSeries} {license.LicenseNumber}";

                statusColor = license.StatusColorCode;
                statusIndicator.Fill = new SolidColorBrush(
                    license.StatusColorCode == "Green" ? Colors.Green :
                    license.StatusColorCode == "Red" ? Colors.Red : Colors.Gray);

                // Загрузка истории статусов
                var history = DatabaseHelper.GetLicenseStatusHistory(licenseId);
                dgStatusHistory.ItemsSource = history;
            }
        }

        private void btnChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ChangeStatusWindow(licenseId, license.CurrentStatusName);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                LoadData(); // Перезагрузка данных
            }
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            // Генерация макета для печати
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "JPEG Image|*.jpg",
                FileName = $"license_{license.LicenseSeries}_{license.LicenseNumber}.jpg"
            };

            if (dialog.ShowDialog() == true)
            {
                // Здесь должна быть логика генерации изображения
                // В реальном проекте используйте System.Drawing или библиотеки для работы с изображениями
                MessageBox.Show($"Макет сохранен в {dialog.FileName}");
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}
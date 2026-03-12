using System.Linq;
using System.Windows;
using TrafficPoliceAppWPF.Models;

namespace TrafficPoliceAppWPF
{
    public partial class DriverCardWindow : Window
    {
        private int driverId;
        private DriverModel driver;

        public DriverCardWindow(int driverId)
        {
            InitializeComponent();
            this.driverId = driverId;
            LoadDriverData();
            LoadLicenses();
        }

        private void LoadDriverData()
        {
            var drivers = DatabaseHelper.GetAllDrivers();
            driver = drivers.FirstOrDefault(d => d.Id == driverId);

            if (driver != null)
            {
                txtFullName.Text = $"{driver.LastName} {driver.FirstName} {driver.MiddleName}".Trim();
                txtPassport.Text = $"{driver.PassportSerial} {driver.PassportNumber}".Trim();
                txtPhone.Text = driver.Phone;
                txtEmail.Text = driver.Email;
            }
        }

        private void LoadLicenses()
        {
            var licenses = DatabaseHelper.GetLicensesByDriverId(driverId);
            dgLicenses.ItemsSource = licenses;
        }

        private void btnAddLicense_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddLicenseWindow();
            dialog.Owner = this;

            // Предустановка водителя
            var existingDriverRB = dialog.FindName("rbExistingDriver") as System.Windows.Controls.RadioButton;
            if (existingDriverRB != null)
            {
                existingDriverRB.IsChecked = true;
            }

            // Здесь можно предустановить выбор этого водителя, но это требует доступа к элементам
            // Упрощенно: открываем окно добавления, водитель выберется вручную

            if (dialog.ShowDialog() == true)
            {
                LoadLicenses(); // Перезагрузка списка ВУ
            }
        }

        private void dgLicenses_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgLicenses.SelectedItem is DriverLicenseModel selected)
            {
                var dialog = new LicenseCardWindow(selected.Id);
                dialog.Owner = this;
                if (dialog.ShowDialog() == true)
                {
                    LoadLicenses(); // Перезагрузка после возможных изменений
                }
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
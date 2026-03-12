using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TrafficPoliceAppWPF.Models;

namespace TrafficPoliceAppWPF
{
    public partial class DriversPage : Page
    {
        private List<dynamic> allDrivers;

        public DriversPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Используем новое представление vDriversWithLicenses
            allDrivers = DatabaseHelper.ExecuteQuery(@"
                SELECT Id, FirstName, LastName, MiddleName, 
                       PassportSerial, PassportNumber, Phone, Email,
                       LicensesCount, CurrentLicense
                FROM vDriversWithLicenses
                ORDER BY LastName, FirstName");

            dgDrivers.ItemsSource = allDrivers;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                dgDrivers.ItemsSource = allDrivers;
            }
            else
            {
                var search = txtSearch.Text.ToLower();
                dgDrivers.ItemsSource = allDrivers.Where(d =>
                    (d.LastName != null && d.LastName.ToLower().Contains(search)) ||
                    (d.FirstName != null && d.FirstName.ToLower().Contains(search)) ||
                    (d.MiddleName != null && d.MiddleName.ToLower().Contains(search)) ||
                    (d.PassportSerial != null && d.PassportSerial.ToLower().Contains(search)) ||
                    (d.PassportNumber != null && d.PassportNumber.ToLower().Contains(search))
                ).ToList();
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void dgDrivers_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgDrivers.SelectedItem != null)
            {
                dynamic selected = dgDrivers.SelectedItem;
                int driverId = selected.Id;

                var dialog = new DriverCardWindow(driverId);
                dialog.Owner = Window.GetWindow(this);
                dialog.ShowDialog();
            }
        }
    }
}
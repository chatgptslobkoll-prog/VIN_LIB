using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using TrafficPoliceAppWPF.Models;

namespace TrafficPoliceAppWPF
{
    public partial class ChangeStatusWindow : Window
    {
        private int licenseId;
        private List<LicenseStatusModel> allStatuses;
        private string currentStatus;

        public ChangeStatusWindow(int licenseId, string currentStatus)
        {
            InitializeComponent();
            this.licenseId = licenseId;
            this.currentStatus = currentStatus;
            LoadStatuses();
        }

        private void LoadStatuses()
        {
            allStatuses = DatabaseHelper.GetAllLicenseStatuses();
            cmbNewStatus.ItemsSource = allStatuses;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbNewStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите новый статус");
                return;
            }

            var selectedStatus = (LicenseStatusModel)cmbNewStatus.SelectedItem;

            if (selectedStatus.Name == currentStatus)
            {
                MessageBox.Show("Новый статус совпадает с текущим");
                return;
            }

            int userId = AuthService.GetCurrentUser()?.Id ?? 1;
            bool result = DatabaseHelper.ChangeLicenseStatus(licenseId, selectedStatus.Id, txtComment.Text, userId);

            if (result)
            {
                MessageBox.Show("Статус успешно изменен");
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Ошибка при изменении статуса");
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
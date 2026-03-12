using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TrafficPoliceAppWPF.Models;

namespace TrafficPoliceAppWPF
{
    public partial class LicensesPage : Page
    {
        private List<DriverLicenseModel> allLicenses;
        private List<DriverLicenseModel> filteredLicenses;

        public LicensesPage()
        {
            InitializeComponent();
            Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                allLicenses = DatabaseHelper.GetAllDriverLicenses() ?? new List<DriverLicenseModel>();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
                allLicenses = new List<DriverLicenseModel>();
                dgLicenses.ItemsSource = allLicenses;
            }
        }

        private void ApplyFilter()
        {
            try
            {
                if (allLicenses == null)
                {
                    allLicenses = new List<DriverLicenseModel>();
                }

                var searchText = txtSearch?.Text?.ToLower() ?? "";

                string statusFilter = "Все статусы";
                if (cmbStatusFilter?.SelectedItem != null)
                {
                    var selectedItem = cmbStatusFilter.SelectedItem as ComboBoxItem;
                    statusFilter = selectedItem?.Content?.ToString() ?? "Все статусы";
                }

                filteredLicenses = allLicenses.Where(l =>
                {
                    if (l == null) return false;

                    bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                        (!string.IsNullOrEmpty(l.DriverFullName) && l.DriverFullName.ToLower().Contains(searchText)) ||
                        (!string.IsNullOrEmpty(l.LicenseSeries) && (l.LicenseSeries + " " + l.LicenseNumber).ToLower().Contains(searchText)) ||
                        (!string.IsNullOrEmpty(l.LicenseNumber) && (l.LicenseSeries + " " + l.LicenseNumber).ToLower().Contains(searchText));

                    bool matchesStatus = statusFilter == "Все статусы" ||
                                        (!string.IsNullOrEmpty(l.CurrentStatusName) && l.CurrentStatusName == statusFilter);

                    return matchesSearch && matchesStatus;
                }).ToList();

                dgLicenses.ItemsSource = filteredLicenses;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при фильтрации: {ex.Message}");
                dgLicenses.ItemsSource = allLicenses ?? new List<DriverLicenseModel>();
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Проверяем, что страница загружена и данные инициализированы
            if (IsLoaded && allLicenses != null)
            {
                ApplyFilter();
            }
        }

        private void btnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            if (txtSearch != null)
                txtSearch.Text = "";

            if (cmbStatusFilter != null)
                cmbStatusFilter.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new AddLicenseWindow();
                dialog.Owner = Window.GetWindow(this);
                if (dialog.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна добавления: {ex.Message}");
            }
        }

        private void dgLicenses_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                if (dgLicenses.SelectedItem is DriverLicenseModel selected)
                {
                    var dialog = new LicenseCardWindow(selected.Id);
                    dialog.Owner = Window.GetWindow(this);
                    if (dialog.ShowDialog() == true)
                    {
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии карточки ВУ: {ex.Message}");
            }
        }
    }
}
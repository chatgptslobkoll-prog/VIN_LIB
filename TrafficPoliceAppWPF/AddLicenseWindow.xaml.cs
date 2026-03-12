using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TrafficPoliceAppWPF.Models;

namespace TrafficPoliceAppWPF
{
    public partial class AddLicenseWindow : Window
    {
        private List<DriverModel> allDrivers;
        private List<LicenseCategoryModel> allCategories;
        private List<dynamic> driverItems;

        public AddLicenseWindow()
        {
            InitializeComponent();
            Loaded += AddLicenseWindow_Loaded;
        }

        private void AddLicenseWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadData();

                // Установка дат по умолчанию
                dpIssueDate.SelectedDate = DateTime.Today;
                dpExpiryDate.SelectedDate = DateTime.Today.AddYears(10);

                // Установка начальной видимости панелей
                UpdatePanelsVisibility();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}");
            }
        }

        private void LoadData()
        {
            // Загрузка водителей
            allDrivers = DatabaseHelper.GetAllDrivers() ?? new List<DriverModel>();

            driverItems = allDrivers.Select(d => new
            {
                d.Id,
                FullName = $"{d.LastName} {d.FirstName} {d.MiddleName}".Trim(),
                DisplayName = $"{d.LastName} {d.FirstName} {d.MiddleName}".Trim()
            }).Cast<dynamic>().ToList();

            lbDrivers.ItemsSource = driverItems;

            // Загрузка категорий
            allCategories = DatabaseHelper.GetAllLicenseCategories() ?? new List<LicenseCategoryModel>();

            // Инициализируем IsSelected = false для всех категорий
            foreach (var cat in allCategories)
            {
                cat.IsSelected = false;
            }

            lbCategories.ItemsSource = allCategories;
        }

        private void UpdatePanelsVisibility()
        {
            if (panelExistingDriver != null && panelNewDriver != null)
            {
                panelExistingDriver.Visibility = rbExistingDriver.IsChecked == true ?
                    Visibility.Visible : Visibility.Collapsed;
                panelNewDriver.Visibility = rbNewDriver.IsChecked == true ?
                    Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void rbDriver_Checked(object sender, RoutedEventArgs e)
        {
            UpdatePanelsVisibility();
        }

        private void txtDriverSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDriverSearch?.Text))
                {
                    lbDrivers.ItemsSource = driverItems;
                }
                else
                {
                    var search = txtDriverSearch.Text.ToLower();
                    var filtered = driverItems
                        .Where(d => d.FullName != null && d.FullName.ToLower().Contains(search))
                        .ToList();

                    lbDrivers.ItemsSource = filtered;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка поиска: {ex.Message}");
            }
        }

        private void lbDrivers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Водитель выбран, можно ничего не делать
        }

        private void CategoryCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            // Обновляем IsSelected в источнике данных
            if (lbCategories?.ItemsSource != null)
            {
                var checkBox = sender as CheckBox;
                if (checkBox?.DataContext is LicenseCategoryModel category)
                {
                    category.IsSelected = checkBox.IsChecked == true;
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (rbExistingDriver.IsChecked == true && lbDrivers.SelectedItem == null)
                {
                    MessageBox.Show("Выберите водителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (rbNewDriver.IsChecked == true)
                {
                    if (string.IsNullOrWhiteSpace(txtLastName?.Text) || string.IsNullOrWhiteSpace(txtFirstName?.Text))
                    {
                        MessageBox.Show("Заполните фамилию и имя водителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                if (string.IsNullOrWhiteSpace(txtLicenseNumber?.Text))
                {
                    MessageBox.Show("Введите номер ВУ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (dpIssueDate?.SelectedDate == null || dpExpiryDate?.SelectedDate == null)
                {
                    MessageBox.Show("Выберите даты выдачи и окончания действия", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var selectedCategories = allCategories?.Where(c => c.IsSelected).Select(c => c.Id).ToList() ?? new List<int>();
                if (selectedCategories.Count == 0)
                {
                    MessageBox.Show("Выберите хотя бы одну категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Создание модели
                var newLicense = new NewLicenseModel
                {
                    DriverId = rbExistingDriver.IsChecked == true ?
                        (int)((dynamic)lbDrivers.SelectedItem).Id : (int?)null,
                    LastName = txtLastName?.Text ?? "",
                    FirstName = txtFirstName?.Text ?? "",
                    MiddleName = txtMiddleName?.Text ?? "",
                    PassportSerial = txtPassportSerial?.Text ?? "",
                    PassportNumber = txtPassportNumber?.Text ?? "",
                    LicenseSeries = txtLicenseSeries?.Text ?? "",
                    LicenseNumber = txtLicenseNumber.Text,
                    IssueDate = dpIssueDate.SelectedDate.Value,
                    ExpiryDate = dpExpiryDate.SelectedDate.Value,
                    IssuedBy = txtIssuedBy?.Text ?? "ГИБДД",
                    SelectedCategoryIds = selectedCategories,
                    Description = txtDescription?.Text ?? ""
                };

                // Сохранение в БД
                int userId = AuthService.GetCurrentUser()?.Id ?? 1;
                int licenseId = DatabaseHelper.AddDriverLicense(newLicense, userId);

                if (licenseId > 0)
                {
                    MessageBox.Show("Водительское удостоверение успешно добавлено", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при добавлении ВУ", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
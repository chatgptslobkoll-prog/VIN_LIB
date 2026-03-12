using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TrafficPoliceAppWPF.Models;
using Microsoft.Win32;

namespace TrafficPoliceAppWPF
{
    public partial class StatisticsPage : Page
    {
        public StatisticsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Заполнение годов для выпадающего списка
            int currentYear = DateTime.Now.Year;
            for (int year = currentYear - 10; year <= currentYear + 2; year++)
            {
                cmbYearIssued.Items.Add(year);
            }
            cmbYearIssued.SelectedItem = currentYear;
        }

        private void cmbYearIssued_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbYearIssued.SelectedItem != null)
            {
                int year = (int)cmbYearIssued.SelectedItem;
                var stats = DatabaseHelper.GetMonthlyIssuedStats(year);
                dgMonthlyStats.ItemsSource = stats;

                // Здесь можно добавить логику построения графика
                // В реальном проекте используйте LiveCharts или другую библиотеку
            }
        }

        private void btnShowByYears_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtStartYear.Text, out int startYear) &&
                int.TryParse(txtEndYear.Text, out int endYear))
            {
                var stats = DatabaseHelper.GetSeizedByYears(startYear, endYear);
                dgSeizedByYears.ItemsSource = stats;
            }
            else
            {
                MessageBox.Show("Введите корректные значения годов");
            }
        }

        private void btnShowByMonths_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtMonthYear.Text, out int year))
            {
                var stats = DatabaseHelper.GetSeizedByMonths(year);
                dgSeizedByMonths.ItemsSource = stats;
            }
            else
            {
                MessageBox.Show("Введите корректный год");
            }
        }

        private void btnShowByDays_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtDayYear.Text, out int year) &&
                int.TryParse(txtDayMonth.Text, out int month))
            {
                if (month < 1 || month > 12)
                {
                    MessageBox.Show("Месяц должен быть от 1 до 12");
                    return;
                }

                var stats = DatabaseHelper.GetSeizedByWeekDays(year, month);
                dgSeizedByDays.ItemsSource = stats;
            }
            else
            {
                MessageBox.Show("Введите корректные год и месяц");
            }
        }

        private void btnExportYears_Click(object sender, RoutedEventArgs e)
        {
            if (dgSeizedByYears.ItemsSource is List<SeizedLicenseStat> data && data.Any())
            {
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = $"seized_by_years_{DateTime.Now:yyyyMMdd}.csv"
                };

                if (dialog.ShowDialog() == true)
                {
                    DatabaseHelper.ExportToCSV(data, dialog.FileName,
                        $"Статистика изъятых ВУ по годам за период {txtStartYear.Text}-{txtEndYear.Text}");
                }
            }
            else
            {
                MessageBox.Show("Нет данных для экспорта");
            }
        }

        private void btnExportMonths_Click(object sender, RoutedEventArgs e)
        {
            if (dgSeizedByMonths.ItemsSource is List<SeizedLicenseStat> data && data.Any())
            {
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = $"seized_by_months_{txtMonthYear.Text}_{DateTime.Now:yyyyMMdd}.csv"
                };

                if (dialog.ShowDialog() == true)
                {
                    DatabaseHelper.ExportToCSV(data, dialog.FileName,
                        $"Статистика изъятых ВУ по месяцам за {txtMonthYear.Text} год");
                }
            }
            else
            {
                MessageBox.Show("Нет данных для экспорта");
            }
        }

        private void btnExportDays_Click(object sender, RoutedEventArgs e)
        {
            if (dgSeizedByDays.ItemsSource is List<SeizedLicenseStat> data && data.Any())
            {
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = $"seized_by_weekdays_{txtDayYear.Text}_{txtDayMonth.Text}_{DateTime.Now:yyyyMMdd}.csv"
                };

                if (dialog.ShowDialog() == true)
                {
                    DatabaseHelper.ExportToCSV(data, dialog.FileName,
                        $"Статистика изъятых ВУ по дням недели за {txtDayMonth.Text}.{txtDayYear.Text}");
                }
            }
            else
            {
                MessageBox.Show("Нет данных для экспорта");
            }
        }
    }
}
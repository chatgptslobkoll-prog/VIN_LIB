using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;

namespace TrafficPoliceAppWPF
{
    public partial class APILoadDialog : Window
    {
        public APILoadDialog()
        {
            InitializeComponent();
            this.Owner = Application.Current.MainWindow;
        }

        private async void btnStartLoad_Click(object sender, RoutedEventArgs e)
        {
            await LoadFinesFromAPI();
        }

        private async Task LoadFinesFromAPI()
        {
            try
            {
                // Блокируем кнопки
                btnStartLoad.IsEnabled = false;
                btnClose.IsEnabled = false;
                progressBar.Visibility = Visibility.Visible;
                txtLog.Clear();

                string participant = txtParticipant.Text.Trim();
                string date = dpStartDate.SelectedDate?.ToString("yyyy-MM-dd") ?? "2018-01-01";

                Log($"Начинаем загрузку для участника {participant} с даты {date}...");

                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);

                    string url = $"http://solutions2019.hakta.pro/api/getFines?modified={date} 00:00:00&participant={participant}";
                    Log($"URL: {url}");

                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        Log($"Успешно загружено! Размер данных: {json.Length} символов");
                        Log("Первые 500 символов:");
                        Log(json.Substring(0, Math.Min(500, json.Length)));

                        // Здесь будет парсинг и сохранение в БД
                        progressBar.Value = 100;
                        txtStatus.Text = "Загрузка завершена успешно!";
                    }
                    else
                    {
                        Log($"Ошибка HTTP: {response.StatusCode} - {response.ReasonPhrase}");
                        txtStatus.Text = "Ошибка загрузки";
                    }
                }
            }
            catch (TaskCanceledException)
            {
                Log("Ошибка: Превышен таймаут ожидания ответа от сервера");
                txtStatus.Text = "Таймаут соединения";
            }
            catch (HttpRequestException ex)
            {
                Log($"Ошибка соединения: {ex.Message}");
                txtStatus.Text = "Ошибка соединения";
            }
            catch (Exception ex)
            {
                Log($"Неожиданная ошибка: {ex.Message}");
                txtStatus.Text = "Критическая ошибка";
            }
            finally
            {
                // Разблокируем кнопки
                btnStartLoad.IsEnabled = true;
                btnClose.IsEnabled = true;
            }
        }

        private void Log(string message)
        {
            Dispatcher.Invoke(() =>
            {
                txtLog.AppendText($"{DateTime.Now:HH:mm:ss} - {message}\n");
                txtLog.ScrollToEnd();
            });
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
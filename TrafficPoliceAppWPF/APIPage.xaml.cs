using System;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;

namespace TrafficPoliceAppWPF
{
    public partial class APIPage : Page
    {
        public APIPage()
        {
            InitializeComponent();
        }

        private async void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = $"http://solutions2019.hakta.pro/api/getFines?modified=2018-01-01 00:00:00&participant={txtParticipant.Text}";
                    var response = await client.GetAsync(url);
                    txtLog.Text = await response.Content.ReadAsStringAsync();
                }
            }
            catch (Exception ex)
            {
                txtLog.Text = ex.Message;
            }
        }
    }
}
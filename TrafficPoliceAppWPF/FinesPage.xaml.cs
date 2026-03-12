using System.Windows;
using System.Windows.Controls;

namespace TrafficPoliceAppWPF
{
    public partial class FinesPage : Page
    {
        public FinesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgFines.ItemsSource = DatabaseHelper.GetAllFines();
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Загрузка из API");
        }
    }
}
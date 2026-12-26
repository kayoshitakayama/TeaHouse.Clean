using System.Windows;

namespace TeaHouse.PL.Views
{
    public partial class AdminScheduleDetailsWindow : Window
    {
        public AdminScheduleDetailsWindow() { InitializeComponent(); }
        private void BtnClose_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
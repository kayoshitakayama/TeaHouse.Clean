using System.Windows;

namespace TeaHouse.PL.Views
{
    public partial class EventDetailsWindow : Window
    {
        public EventDetailsWindow()
        {
            InitializeComponent();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
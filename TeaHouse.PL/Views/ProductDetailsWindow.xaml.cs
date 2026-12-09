using System.Windows;

namespace TeaHouse.PL.Views
{
    public partial class ProductDetailsWindow : Window
    {
        public ProductDetailsWindow()
        {
            InitializeComponent();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
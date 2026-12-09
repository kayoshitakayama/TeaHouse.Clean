using System.Windows;

namespace TeaHouse.PL.Views
{
    public partial class PaymentWindow : Window
    {
        public bool IsPaid { get; private set; } = false;

        public PaymentWindow()
        {
            InitializeComponent();
        }

        private void BtnPay_Click(object sender, RoutedEventArgs e)
        {
            IsPaid = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
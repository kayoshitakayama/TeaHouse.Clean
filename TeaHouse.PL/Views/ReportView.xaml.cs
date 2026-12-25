using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TeaHouse.PL.Views
{
    public partial class ReportView : UserControl
    {
        public ReportView()
        {
            InitializeComponent();
        }

        private void DateBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем только цифры
            e.Handled = !char.IsDigit(e.Text[0]);
        }

        private void DateBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            var digits = string.Empty;
            foreach (char c in tb.Text)
                if (char.IsDigit(c)) digits += c;

            if (digits.Length > 6) digits = digits.Substring(0, 6);

            string formatted = digits;
            if (digits.Length >= 2) formatted = digits.Substring(0, 2);
            if (digits.Length >= 3) formatted += "." + digits.Substring(2, Math.Min(2, digits.Length - 2));
            if (digits.Length >= 5) formatted += "." + digits.Substring(4, Math.Min(2, digits.Length - 4));

            if (tb.Text != formatted)
            {
                int pos = tb.CaretIndex;
                tb.Text = formatted;
                tb.CaretIndex = Math.Min(pos, formatted.Length);
            }
        }
    }
}
// ==================== ProductEditWindow.xaml.cs ====================
using System;
using System.Windows;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.PL
{
    public partial class ProductEditWindow : Window
    {
        public EditProductDto EditDto { get; private set; }

        public ProductEditWindow(EditProductDto product = null)
        {
            InitializeComponent();

            // В XAML есть cmbCategory — просто скрываем, т.к. категорий больше нет
            if (cmbCategory != null)
                cmbCategory.Visibility = Visibility.Collapsed;

            if (product != null)
            {
                Title = "Редактирование товара";
                EditDto = product;

                txtTitle.Text = product.Name;
                txtPrice.Text = product.Price.ToString("0.00");
                txtStock.Text = product.StockQuantity.ToString();
            }
            else
            {
                Title = "Добавление товара";
                EditDto = new EditProductDto { IsActive = true };
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Введите корректный остаток");
                return;
            }

            EditDto.Name = txtTitle.Text.Trim();
            EditDto.Price = price;
            EditDto.StockQuantity = stock;
            EditDto.IsActive = true;

            DialogResult = true;
        }
    }
}
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TeaHouse.Interfaces.DTO
{
    // DTO позиции корзины (с INotifyPropertyChanged для привязки в WPF — спорное решение для слоя Interfaces)
    public class CartItemDto : INotifyPropertyChanged
    {
        // id товара
        public int ProductId { get; set; }

        // путь к картинке
        public string ImagePath { get; set; }

        private string _name;
        // название товара
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        private decimal _salePrice;
        // цена продажи
        public decimal SalePrice
        {
            get => _salePrice;
            set { _salePrice = value; OnPropertyChanged(); }
        }

        private int _quantity;
        // количество
        public int Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(); OnPropertyChanged(nameof(Total)); }
        }

        // сумма по позиции
        public decimal Total => SalePrice * Quantity;

        // событие изменения свойства
        public event PropertyChangedEventHandler PropertyChanged;

        // уведомление об изменении свойства
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
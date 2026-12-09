using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TeaHouse.Interfaces.DTO
{
    // Добавляем INotifyPropertyChanged, так как WPF ругается на PropertyChanged
    public class CartItemDto : INotifyPropertyChanged
    {
        public int ProductId { get; set; }

        public string ImagePath { get; set; }

        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        private decimal _price;
        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(); OnPropertyChanged(nameof(Total)); }
        }

        public decimal Total => Price * Quantity;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
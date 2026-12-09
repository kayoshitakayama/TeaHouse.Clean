using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TeaHouse.Interfaces.DTO
{
    public class ProductDto : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }

        public string ImagePath { get; set; }

        private int _inCartQuantity;
        public int InCartQuantity
        {
            get => _inCartQuantity;
            set
            {
                _inCartQuantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(AvailableQuantity));
            }
        }

        public int AvailableQuantity => StockQuantity - InCartQuantity;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
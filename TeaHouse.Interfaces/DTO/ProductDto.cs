using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TeaHouse.Interfaces.DTO
{
    // DTO товара (с INotifyPropertyChanged для WPF — спорно для слоя Interfaces)
    public class ProductDto : INotifyPropertyChanged
    {
        // id товара
        public int Id { get; set; }

        // id категории
        public int CategoryId { get; set; }

        // название
        public string Name { get; set; }

        // описание
        public string Description { get; set; }

        // закупочная цена
        public decimal PurchasePrice { get; set; }

        // цена продажи
        public decimal SalePrice { get; set; }

        // остаток на складе
        public int StockQuantity { get; set; }

        // активен ли товар
        public bool IsActive { get; set; }

        // путь к картинке
        public string ImagePath { get; set; }

        private int _inCartQuantity;
        // сколько единиц уже в корзине (UI-состояние)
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

        // сколько ещё можно добавить в корзину
        public int AvailableQuantity => StockQuantity - InCartQuantity;

        // событие изменения свойства
        public event PropertyChangedEventHandler PropertyChanged;

        // уведомление об изменении свойства
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
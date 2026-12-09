using System;
using System.Linq;
using System.Windows.Input;
using TeaHouse.Interfaces.DTO;
using TeaHouse.PL.MVVM;

namespace TeaHouse.PL.ViewModels
{
    public class ProductDetailsViewModel : BaseViewModel
    {
        #region Fields
        private readonly MainViewModel _mainViewModel;
        private readonly ProductDto _product;
        #endregion

        #region Properties
        public ProductDto Product => _product;

        /// <summary>
        /// Текущее количество товара в корзине
        /// </summary>
        public int InCartQuantity => _mainViewModel.Cart.FirstOrDefault(c => c.ProductId == _product.Id)?.Quantity ?? 0;

        /// <summary>
        /// Доступное количество с учетом корзины
        /// </summary>
        public int AvailableQuantity => _product.StockQuantity - InCartQuantity;
        #endregion

        #region Commands
        public ICommand AddCommand { get; }
        public ICommand RemoveCommand { get; }
        #endregion

        #region Constructor
        public ProductDetailsViewModel(ProductDto product, MainViewModel mainViewModel)
        {
            _product = product;
            _mainViewModel = mainViewModel;

            AddCommand = new RelayCommand(_ =>
            {
                _mainViewModel.AddToCart(_product);
                OnPropertyChanged(nameof(InCartQuantity));
                OnPropertyChanged(nameof(AvailableQuantity));
            });

            RemoveCommand = new RelayCommand(_ =>
            {
                var item = _mainViewModel.Cart.FirstOrDefault(c => c.ProductId == _product.Id);
                if (item != null)
                {
                    _mainViewModel.RemoveOneFromCart(item);
                    OnPropertyChanged(nameof(InCartQuantity));
                    OnPropertyChanged(nameof(AvailableQuantity));
                }
            });
        }
        #endregion
    }
}
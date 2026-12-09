using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.MVVM;

namespace TeaHouse.PL.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        #region Fields & Services
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;
        private readonly ICategoryService _categoryService;
        private List<ProductDto> _allProducts;
        #endregion

        #region Properties
        public UserDto CurrentUser { get; }

        private ObservableCollection<ProductDto> _products;
        public ObservableCollection<ProductDto> Products
        {
            get => _products;
            set { _products = value; OnPropertyChanged(); }
        }

        public ObservableCollection<SalePointDto> SalePoints { get; set; } = new ObservableCollection<SalePointDto>();

        private ObservableCollection<CartItemDto> _cart = new ObservableCollection<CartItemDto>();
        public ObservableCollection<CartItemDto> Cart
        {
            get => _cart;
            set { _cart = value; OnPropertyChanged(); UpdateTotals(); }
        }

        private bool _isCatalogVisible = true;
        public bool IsCatalogVisible { get => _isCatalogVisible; set { _isCatalogVisible = value; OnPropertyChanged(); } }

        private bool _isCartVisible = false;
        public bool IsCartVisible { get => _isCartVisible; set { _isCartVisible = value; OnPropertyChanged(); } }

        public ObservableCollection<CategoryDto> Categories { get; set; } = new ObservableCollection<CategoryDto>();
        private CategoryDto _selectedCategory;
        public CategoryDto SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> SortOptions { get; set; } = new ObservableCollection<string> { "По алфавиту", "По возрастанию", "По убыванию" };
        private string _selectedSort = "По алфавиту";
        public string SelectedSort { get => _selectedSort; set { _selectedSort = value; OnPropertyChanged(); } }

        private bool _isPickupSelected = true;
        public bool IsPickupSelected
        {
            get => _isPickupSelected;
            set
            {
                _isPickupSelected = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsDeliverySelected));
                OnPropertyChanged(nameof(IsAddressEnabled));
                OnPropertyChanged(nameof(IsPickupEnabled));
                UpdateTotals();
            }
        }

        public bool IsDeliverySelected
        {
            get => !_isPickupSelected;
            set
            {
                _isPickupSelected = !value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPickupSelected));
                OnPropertyChanged(nameof(IsAddressEnabled));
                OnPropertyChanged(nameof(IsPickupEnabled));
                UpdateTotals();
            }
        }

        public bool IsAddressEnabled => IsDeliverySelected;
        public bool IsPickupEnabled => IsPickupSelected;

        private string _deliveryAddress;
        public string DeliveryAddress
        {
            get => _deliveryAddress;
            set { _deliveryAddress = value; OnPropertyChanged(); ValidateAddress(); }
        }

        private bool _isAddressValid = false;
        public bool IsAddressValid { get => _isAddressValid; set { _isAddressValid = value; OnPropertyChanged(); } }

        private decimal _subTotal;
        public decimal SubTotal { get => _subTotal; set { _subTotal = value; OnPropertyChanged(); } }

        private decimal _deliveryCost;
        public decimal DeliveryCost { get => _deliveryCost; set { _deliveryCost = value; OnPropertyChanged(); } }

        private decimal _totalCost;
        public decimal TotalCost { get => _totalCost; set { _totalCost = value; OnPropertyChanged(); } }

        private bool _isCatalogEmpty;
        public bool IsCatalogEmpty { get => _isCatalogEmpty; set { _isCatalogEmpty = value; OnPropertyChanged(); } }
        #endregion

        #region Commands
        public ICommand ShowCatalogCommand { get; }
        public ICommand ShowCartCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand AddToCartCommand { get; }
        public ICommand RemoveOneFromCartCommand { get; }
        public ICommand RemoveAllFromCartCommand { get; }
        public ICommand CheckoutCommand { get; }
        public ICommand OpenProductDetailsCommand { get; }
        #endregion

        #region Constructor
        public MainViewModel(IProductService productService, IOrderService orderService, IUserService userService, ICategoryService categoryService, UserDto currentUser)
        {
            _productService = productService;
            _orderService = orderService;
            _userService = userService;
            _categoryService = categoryService;
            CurrentUser = currentUser;

            ShowCatalogCommand = new RelayCommand(_ => { IsCatalogVisible = true; IsCartVisible = false; });
            ShowCartCommand = new RelayCommand(_ => { IsCatalogVisible = false; IsCartVisible = true; });
            SearchCommand = new RelayCommand(_ => ApplyFilters());

            AddToCartCommand = new RelayCommand(param =>
            {
                if (param is ProductDto p) AddToCart(p);
                else if (param is CartItemDto c) AddToCartFromCart(c);
            });

            RemoveOneFromCartCommand = new RelayCommand(param =>
            {
                if (param is ProductDto p) RemoveOneFromCatalog(p);
                else if (param is CartItemDto c) RemoveOneFromCart(c);
            });

            RemoveAllFromCartCommand = new RelayCommand(param => RemoveAllFromCart(param as CartItemDto));
            CheckoutCommand = new RelayCommand(_ => Checkout(), _ => Cart.Any());
            OpenProductDetailsCommand = new RelayCommand(param => OpenDetails(param as ProductDto));

            // Порядок важен: сначала данные, потом категории (которые вызовут фильтрацию)
            LoadData();
            LoadSalePoints();
            LoadCategories();
        }
        #endregion

        #region Data Loading
        /// <summary>
        /// Загружает товары из БД
        /// </summary>
        private void LoadData()
        {
            try
            {
                _allProducts = _productService.GetAllProducts().ToList(); // <-- Сохраняем полный список
                Products = new ObservableCollection<ProductDto>(_allProducts); // <-- Отображаем
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        /// <summary>
        /// Загружает точки самовывоза из БД
        /// </summary>
        private void LoadSalePoints()
        {
            try
            {
                var points = _orderService.GetSalePoints();
                SalePoints.Clear();
                foreach (var p in points) SalePoints.Add(p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки точек самовывоза: " + ex.Message);
            }
        }

        /// <summary>
        /// Загружает категории из БД и добавляет виртуальную "Все категории"
        /// </summary>
        private void LoadCategories()
        {
            try
            {
                Categories.Clear();
                Categories.Add(new CategoryDto { Id = 0, Name = "Все категории" });

                var dbCategories = _categoryService.GetAllCategories();
                foreach (var cat in dbCategories) Categories.Add(cat);

                // Установка SelectedCategory вызовет ApplyFilters
                SelectedCategory = Categories.FirstOrDefault();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий: " + ex.Message);
            }
        }
        #endregion

        #region Catalog & Filtering
        /// <summary>
        /// Применяет фильтрацию по категории и сортировку
        /// </summary>
        private void ApplyFilters()
        {
            if (_allProducts == null) return; // Защита, если данные еще не загрузились

            var filtered = _allProducts.AsEnumerable();

            // 1. Сначала фильтруем по категории
            if (SelectedCategory != null && SelectedCategory.Id != 0)
            {
                filtered = filtered.Where(p => p.CategoryId == SelectedCategory.Id);
            }

            // 2. Затем сортируем (обратите внимание: это отдельный if-else, а не продолжение предыдущего)
            if (SelectedSort == "По возрастанию")
                filtered = filtered.OrderBy(p => p.SalePrice);
            else if (SelectedSort == "По убыванию")
                filtered = filtered.OrderByDescending(p => p.SalePrice);
            else
                filtered = filtered.OrderBy(p => p.Name);

            // 3. Обновляем UI
            IsCatalogEmpty = !filtered.Any();
            Products = new ObservableCollection<ProductDto>(filtered);
        }

        /// <summary>
        /// Открывает окно деталей товара
        /// </summary>
        private void OpenDetails(ProductDto product)
        {
            if (product == null) return;
            var vm = new ProductDetailsViewModel(product, this);
            var detailsWindow = new Views.ProductDetailsWindow { DataContext = vm };
            detailsWindow.ShowDialog();
        }
        #endregion

        #region Cart Logic
        /// <summary>
        /// Возвращает количество товара в корзине
        /// </summary>
        public int GetQuantityInCart(int productId)
        {
            return Cart.FirstOrDefault(c => c.ProductId == productId)?.Quantity ?? 0;
        }

        /// <summary>
        /// Добавляет товар в корзину из каталога
        /// </summary>
        public void AddToCart(ProductDto product)
        {
            if (product == null) return;
            var existing = Cart.FirstOrDefault(c => c.ProductId == product.Id);
            if (existing != null)
            {
                if (existing.Quantity < product.StockQuantity) existing.Quantity++;
            }
            else
            {
                Cart.Add(new CartItemDto { ProductId = product.Id, Name = product.Name, SalePrice = product.SalePrice, Quantity = 1 });
            }   
            UpdateTotals();
            product.InCartQuantity = existing?.Quantity ?? 1;
            OnPropertyChanged(nameof(Products));
        }

        /// <summary>
        /// Добавляет товар в корзину из самой корзины (кнопка "+")
        /// </summary>
        private void AddToCartFromCart(CartItemDto item)
        {
            var product = Products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product != null && item.Quantity < product.StockQuantity)
            {
                item.Quantity++;
                product.InCartQuantity = item.Quantity;
                UpdateTotals();
            }
        }

        /// <summary>
        /// Удаляет одну единицу товара из корзины (из каталога, кнопка "-")
        /// </summary>
        private void RemoveOneFromCatalog(ProductDto product)
        {
            var item = Cart.FirstOrDefault(c => c.ProductId == product.Id);
            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity <= 0) Cart.Remove(item);
                product.InCartQuantity = item.Quantity <= 0 ? 0 : item.Quantity;
                UpdateTotals();
            }
        }

        /// <summary>
        /// Удаляет одну единицу товара из корзины (из корзины, кнопка "-")
        /// </summary>
        public void RemoveOneFromCart(CartItemDto item)
        {
            if (item == null) return;
            item.Quantity--;
            if (item.Quantity <= 0) Cart.Remove(item);

            var product = Products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product != null) product.InCartQuantity = item.Quantity <= 0 ? 0 : item.Quantity;
            UpdateTotals();
        }

        /// <summary>
        /// Полностью удаляет товар из корзины (кнопка "мусорка")
        /// </summary>
        private void RemoveAllFromCart(CartItemDto item)
        {
            if (item != null) Cart.Remove(item);
            var product = Products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product != null) product.InCartQuantity = 0;
            UpdateTotals();
        }
        #endregion

        #region Checkout & Totals
        /// <summary>
        /// Пересчитывает итоговые суммы
        /// </summary>
        private void UpdateTotals()
        {
            SubTotal = Cart.Sum(c => c.Total);
            DeliveryCost = (IsDeliverySelected && SubTotal < 2000 && SubTotal > 0) ? 300 : 0;
            TotalCost = SubTotal + DeliveryCost;
        }

        /// <summary>
        /// Валидация адреса доставки
        /// </summary>
        private void ValidateAddress()
        {
            IsAddressValid = DeliveryAddress?.Length > 5 && DeliveryAddress.Any(char.IsDigit);
        }

        /// <summary>
        /// Оформление заказа с имитацией оплаты
        /// </summary>
        private void Checkout()
        {
            if (IsDeliverySelected && !IsAddressValid)
            {
                MessageBox.Show("Введите корректный адрес доставки!", "Ошибка");
                return;
            }

            var paymentWindow = new Views.PaymentWindow();
            paymentWindow.ShowDialog();

            if (paymentWindow.IsPaid)
            {
                MessageBox.Show("Заказ оформлен!", "Успех");
                // Сброс InCartQuantity у товаров
                foreach (var item in Cart)
                {
                    var product = Products.FirstOrDefault(p => p.Id == item.ProductId);
                    if (product != null) product.InCartQuantity = 0;
                }
                Cart.Clear();
                UpdateTotals();
                IsCatalogVisible = true;
                IsCartVisible = false;
            }
        }
        #endregion
    }
}
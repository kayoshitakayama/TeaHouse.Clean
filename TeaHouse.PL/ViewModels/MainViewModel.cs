using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TeaHouse.BLL.Services;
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
        private readonly ICeremonyService _ceremonyService;
        private List<ProductDto> _allProducts;
        private decimal _amountToFreeDelivery;
        public decimal AmountToFreeDelivery
        {
            get => _amountToFreeDelivery;
            set { _amountToFreeDelivery = value; OnPropertyChanged(); }
        }

        public bool ShowFreeDeliveryHint => AmountToFreeDelivery > 0;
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

        public int? SelectedSalePointId { get; set; }

        private bool _isProfileVisible = false;
        public bool IsProfileVisible
        {
            get => _isProfileVisible;
            set { _isProfileVisible = value; OnPropertyChanged(); }
        }

        public string EditFullName { get; set; }
        public string EditPhone { get; set; }

        private string _profileFullName;
        public string ProfileFullName
        {
            get => _profileFullName;
            set { _profileFullName = value; OnPropertyChanged(); }
        }

        private string _profilePhone;
        public string ProfilePhone
        {
            get => _profilePhone;
            set { _profilePhone = value; OnPropertyChanged(); }
        }

        private DateTime _profileRegistrationDate;
        public DateTime ProfileRegistrationDate
        {
            get => _profileRegistrationDate;
            set { _profileRegistrationDate = value; OnPropertyChanged(); }
        }

        private decimal _userTotalSpent;
        public decimal UserTotalSpent
        {
            get => _userTotalSpent;
            set { _userTotalSpent = value; OnPropertyChanged(); }
        }

        public ObservableCollection<OrderDto> UserOrders { get; set; } = new ObservableCollection<OrderDto>();

        private string _profileDateFrom;
        public string ProfileDateFrom
        {
            get => _profileDateFrom;
            set
            {
                _profileDateFrom = value;
                OnPropertyChanged();
                ApplyUserOrdersFilter();
            }
        }

        private string _profileDateTo;
        public string ProfileDateTo
        {
            get => _profileDateTo;
            set
            {
                _profileDateTo = value;
                OnPropertyChanged();
                ApplyUserOrdersFilter();
            }
        }

        private bool _isEditingProfile = false;
        public bool IsEditingProfile
        {
            get => _isEditingProfile;
            set { _isEditingProfile = value; OnPropertyChanged(); }
        }

        public bool IsProfileReadOnly => !IsEditingProfile;
        private bool _isEventsVisible = false;
        public bool IsEventsVisible
        {
            get => _isEventsVisible;
            set { _isEventsVisible = value; OnPropertyChanged(); }
        }

        private ObservableCollection<EventDayDto> _week1 = new ObservableCollection<EventDayDto>();
        public ObservableCollection<EventDayDto> Week1
        {
            get => _week1;
            set { _week1 = value; OnPropertyChanged(); }
        }

        private ObservableCollection<EventDayDto> _week2 = new ObservableCollection<EventDayDto>();
        public ObservableCollection<EventDayDto> Week2
        {
            get => _week2;
            set { _week2 = value; OnPropertyChanged(); }
        }

        private ObservableCollection<UserBookingDto> _userBookings = new ObservableCollection<UserBookingDto>();
        public ObservableCollection<UserBookingDto> UserBookings
        {
            get => _userBookings;
            set { _userBookings = value; OnPropertyChanged(); }
        }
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
        public ICommand ShowProfileCommand { get; }
        public ICommand EditProfileCommand { get; }
        public ICommand SaveProfileCommand { get; }
        public ICommand CancelEditProfileCommand { get; }
        public ICommand OpenOrderDetailsCommand { get; }
        public ICommand ShowEventsCommand { get; }
        public ICommand OpenEventDetailsCommand { get; }
        #endregion

        #region Constructor
        public MainViewModel(IProductService productService, IOrderService orderService, IUserService userService, ICategoryService categoryService, ICeremonyService ceremonyService, UserDto currentUser)
        {
            _productService = productService;
            _orderService = orderService;
            _userService = userService;
            _categoryService = categoryService;
            _ceremonyService = ceremonyService;
            CurrentUser = currentUser;

            ShowCatalogCommand = new RelayCommand(_ => { IsCatalogVisible = true; IsCartVisible = false; IsProfileVisible = false; IsEventsVisible = false; });
            ShowCartCommand = new RelayCommand(_ => { IsCatalogVisible = false; IsCartVisible = true; IsProfileVisible = false; IsEventsVisible = false; });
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

            ShowProfileCommand = new RelayCommand(_ =>
            {
                IsCatalogVisible = false;
                IsCartVisible = false;
                IsProfileVisible = true;
                IsEventsVisible = false;
                LoadProfileData();
            });

            EditProfileCommand = new RelayCommand(_ =>
            {
                EditFullName = CurrentUser.FullName;
                EditPhone = CurrentUser.Phone;
                OnPropertyChanged(nameof(EditFullName));
                OnPropertyChanged(nameof(EditPhone));
                IsEditingProfile = true;
            }, _ => !IsEditingProfile);

            SaveProfileCommand = new RelayCommand(_ =>
            {
                try
                {
                    _userService.UpdateProfile(CurrentUser.Id, EditFullName, EditPhone);

                    ProfileFullName = EditFullName;
                    ProfilePhone = EditPhone;
                    CurrentUser.FullName = EditFullName;
                    CurrentUser.Phone = EditPhone;

                    IsEditingProfile = false;
                }
                catch (Exception ex)
                {

                    MessageBox.Show(ex.Message, "Ошибка");
                }
            }, _ => IsEditingProfile);

            CancelEditProfileCommand = new RelayCommand(_ => { IsEditingProfile = false; }, _ => IsEditingProfile);

            OpenOrderDetailsCommand = new RelayCommand(param =>
            {
                if (param is OrderDto order)
                {
                    var full = _orderService.GetOrderDetails(order.Id);
                    var vm = new OrderDetailsViewModel(full);
                    var win = new Views.OrderDetailsWindow { DataContext = vm };
                    win.ShowDialog();
                }
            });

            ShowEventsCommand = new RelayCommand(_ =>
            {
                IsCatalogVisible = false;
                IsCartVisible = false;
                IsProfileVisible = false;
                IsEventsVisible = true;
                LoadEvents();
            });

            OpenEventDetailsCommand = new RelayCommand(param =>
            {
                if (param is EventScheduleItemDto item && !item.IsPast)
                {
                    var vm = new EventDetailsViewModel(item, _ceremonyService, CurrentUser);
                    var win = new Views.EventDetailsWindow { DataContext = vm };
                    win.ShowDialog();
                    if (IsProfileVisible) LoadProfileData();
                }
            });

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

        private void LoadEvents()
        {
            try
            {
                var days = _ceremonyService.GetTwoWeekSchedule();
                Week1 = new ObservableCollection<EventDayDto>(days.Take(7));
                Week2 = new ObservableCollection<EventDayDto>(days.Skip(7).Take(7));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки мероприятий: " + ex.Message);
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
            var deliveryType = IsDeliverySelected ? "Delivery" : "Pickup";

            DeliveryCost = _orderService.CalculateDeliveryCost(deliveryType, SubTotal);
            TotalCost = SubTotal + DeliveryCost;

            AmountToFreeDelivery = _orderService.CalculateAmountToFreeDelivery(deliveryType, SubTotal);
            OnPropertyChanged(nameof(AmountToFreeDelivery));
            OnPropertyChanged(nameof(ShowFreeDeliveryHint));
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

            if (IsPickupSelected && SelectedSalePointId == null)
            {
                MessageBox.Show("Выберите точку самовывоза!", "Ошибка");
                return;
            }

            var paymentWindow = new Views.PaymentWindow();
            paymentWindow.ShowDialog();

            if (!paymentWindow.IsPaid) return;

            try
            {
                var orderDto = new OrderCreateDto
                {
                    UserId = CurrentUser.Id,
                    SalePointId = IsPickupSelected ? SelectedSalePointId : null,
                    DeliveryAddress = IsDeliverySelected ? DeliveryAddress : string.Empty,
                    DeliveryType = IsDeliverySelected ? "Delivery" : "Pickup",
                    Items = Cart.ToList()
                };

                _orderService.CreateOrder(orderDto);
                MessageBox.Show("Заказ оформлен!", "Успех");

                foreach (var item in Cart)
                {
                    var product = Products.FirstOrDefault(p => p.Id == item.ProductId);
                    if (product != null) product.InCartQuantity = 0;
                }
                Cart.Clear();
                UpdateTotals();
                IsCatalogVisible = true;
                IsCartVisible = false;
                if (IsProfileVisible) LoadProfileData();
            }
            catch (Exception ex)
            {
                var msg = ex.ToString();
                var inner = ex.InnerException;
                while (inner != null)
                {
                    msg += "\n--- INNER ---\n" + inner.ToString();
                    inner = inner.InnerException;
                }
                MessageBox.Show(msg, "Ошибка");
            }
        }
        #endregion

        private void LoadProfileData()
        {
            ProfileFullName = CurrentUser.FullName;
            ProfilePhone = CurrentUser.Phone;
            ProfileRegistrationDate = CurrentUser.RegistrationDate;
            UserTotalSpent = _orderService.GetUserTotalSpent(CurrentUser.Id);

            UserOrders = new ObservableCollection<OrderDto>(_orderService.GetUserOrders(CurrentUser.Id));
            UserBookings = new ObservableCollection<UserBookingDto>(_ceremonyService.GetUserBookings(CurrentUser.Id));

            OnPropertyChanged(nameof(UserOrders));
            OnPropertyChanged(nameof(UserBookings));
        }

        private void ApplyUserOrdersFilter()
        {
            var all = _orderService.GetUserOrders(CurrentUser.Id).AsEnumerable();

            if (DateTime.TryParse(ProfileDateFrom, out var from))
                all = all.Where(o => o.CreatedAt.Date >= from.Date);

            if (DateTime.TryParse(ProfileDateTo, out var to))
                all = all.Where(o => o.CreatedAt.Date <= to.Date);

            UserOrders = new ObservableCollection<OrderDto>(all.OrderByDescending(o => o.CreatedAt));
            OnPropertyChanged(nameof(UserOrders));
        }
    }
}
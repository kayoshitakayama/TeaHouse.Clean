using System.Windows;
using TeaHouse.Interfaces.Factories;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.ViewModels;
using TeaHouse.PL.Views;

namespace TeaHouse.PL
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _mainViewModel;
        private readonly IUserService _userService;
        private readonly IUnitOfWorkFactory _uowFactory;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ICategoryService _categoryService;

        public MainWindow(MainViewModel viewModel, IUserService userService, IUnitOfWorkFactory uowFactory,
                          IProductService productService, IOrderService orderService, ICategoryService categoryService)
        {
            InitializeComponent();
            _mainViewModel = viewModel;
            _userService = userService;
            _uowFactory = uowFactory;
            _productService = productService;
            _orderService = orderService;
            _categoryService = categoryService;
            DataContext = _mainViewModel;
        }

        private void BtnLoginAdmin_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow(_userService, isAdmin: true);
            if (loginWindow.ShowDialog() == true)
            {
                // Передаем все зависимости в AdminWindow
                var adminWindow = new AdminWindow(_uowFactory, _userService, _productService, _orderService, _categoryService);
                adminWindow.Show();
                this.Close();
            }
        }

        private void BtnLoginClient_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow(_userService, isAdmin: false);
            if (loginWindow.ShowDialog() == true)
            {
                MessageBox.Show($"Вы вошли как {loginWindow.AuthenticatedUser.FullName}");
            }
        }
    }
}
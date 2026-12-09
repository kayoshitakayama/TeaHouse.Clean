using System.Windows;
using TeaHouse.Interfaces.Factories;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.ViewModels;

namespace TeaHouse.PL.Views
{
    public partial class AdminWindow : Window
    {
        private readonly IUnitOfWorkFactory _uowFactory;
        private readonly IUserService _userService;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ICategoryService _categoryService;

        public AdminWindow(IUnitOfWorkFactory uowFactory, IUserService userService, 
                           IProductService productService, IOrderService orderService, ICategoryService categoryService)
        {
            InitializeComponent();
            _uowFactory = uowFactory;
            _userService = userService;
            _productService = productService;
            _orderService = orderService;
            _categoryService = categoryService;

            // AdminViewModel требует IUnitOfWork. Создаем его через фабрику.
            var uow = _uowFactory.Create();
            DataContext = new AdminViewModel(uow);
        }

        private void BtnLoginClient_Click(object sender, RoutedEventArgs e)
        {
            // Возвращаем вызов окна авторизации
            var loginWindow = new LoginWindow(_userService, isAdmin: false);
            if (loginWindow.ShowDialog() == true)
            {
                // Создаем MainViewModel с авторизованным пользователем
                var mainVm = new MainViewModel(_productService, _orderService, _userService, _categoryService, loginWindow.AuthenticatedUser);
                var mainWindow = new MainWindow(mainVm, _userService, _uowFactory, _productService, _orderService, _categoryService);
                mainWindow.Show();
                this.Close();
            }
        }
    }
}
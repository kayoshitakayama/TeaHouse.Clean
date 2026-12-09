using System.Windows;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.ViewModels;

namespace TeaHouse.PL.Views
{
    public partial class AdminWindow : Window
    {
        private readonly IUnitOfWork _uow;
        private readonly IUserService _userService;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ICategoryService _categoryService;

        public AdminWindow(IUnitOfWork uow, IUserService userService, 
                           IProductService productService, IOrderService orderService, ICategoryService categoryService)
        {
            InitializeComponent();
            _uow = uow;
            _userService = userService;
            _productService = productService;
            _orderService = orderService;
            _categoryService = categoryService;


            DataContext = new AdminViewModel(uow);
        }

        private void BtnLoginClient_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow(_userService, isAdmin: false);
            if (loginWindow.ShowDialog() == true)
            {
                var mainVm = new MainViewModel(_productService, _orderService, _userService, _categoryService, loginWindow.AuthenticatedUser);
                var mainWindow = new MainWindow(mainVm, _userService, _uow, _productService, _orderService, _categoryService);
                mainWindow.Show();
                this.Close();
            }
        }
    }
}
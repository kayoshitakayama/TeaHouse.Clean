using System;
using System.Windows;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.ViewModels;

namespace TeaHouse.PL.Views
{
    public partial class AdminWindow : Window
    {
        #region Fields

        // сервис пользователей для логина
        private readonly IUserService _userService;

        // фабрики для перехода в клиентское окно
        private readonly Func<UserDto, MainViewModel> _mainVmFactory;
        private readonly Func<MainViewModel, MainWindow> _mainWindowFactory;

        #endregion

        #region Constructor

        // конструктор: AdminViewModel и фабрики передаются из DI
        public AdminWindow(
            AdminViewModel adminViewModel,
            IUserService userService,
            Func<UserDto, MainViewModel> mainVmFactory,
            Func<MainViewModel, MainWindow> mainWindowFactory)
        {
            InitializeComponent();

            _userService = userService;
            _mainVmFactory = mainVmFactory;
            _mainWindowFactory = mainWindowFactory;

            DataContext = adminViewModel;
        }

        #endregion

        #region Event Handlers

        // вход как клиент из админ-панели
        private void BtnLoginClient_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow(_userService, isAdmin: false);
            if (loginWindow.ShowDialog() == true)
            {
                var mainVm = _mainVmFactory(loginWindow.AuthenticatedUser);
                var mainWindow = _mainWindowFactory(mainVm);
                mainWindow.Show();
                this.Close();
            }
        }

        private void OrderRow_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var vm = DataContext as AdminViewModel;
            if (vm == null) return;
            vm.OpenSelectedOrderDetails();
        }
        #endregion
    }
}
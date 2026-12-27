using System;
using System.Windows;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.ViewModels;
using TeaHouse.PL.Views;

namespace TeaHouse.PL
{
    public partial class MainWindow : Window
    {
        #region Fields

        // фабрики для создания окон и VM (передаются из DI)
        private readonly Func<UserDto, MainViewModel> _mainVmFactory;
        private readonly Func<MainViewModel, MainWindow> _mainWindowFactory;
        private readonly Func<AdminWindow> _adminWindowFactory;
        private readonly IUserService _userService;

        #endregion

        #region Constructor

        // конструктор: только фабрики и сервис пользователя (без IUnitOfWork)
        public MainWindow(
            MainViewModel viewModel,
            IUserService userService,
            Func<UserDto, MainViewModel> mainVmFactory,
            Func<MainViewModel, MainWindow> mainWindowFactory,
            Func<AdminWindow> adminWindowFactory)
        {
            InitializeComponent();

            _userService = userService;
            _mainVmFactory = mainVmFactory;
            _mainWindowFactory = mainWindowFactory;
            _adminWindowFactory = adminWindowFactory;

            DataContext = viewModel;
        }

        #endregion

        #region Event Handlers

        // вход как администратор
        private void BtnLoginAdmin_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow(_userService, isAdmin: true);
            if (loginWindow.ShowDialog() == true)
            {
                // окно админа создаётся через DI-фабрику
                var adminWindow = _adminWindowFactory();
                adminWindow.Show();
                this.Close();
            }
        }

        // вход как клиент 
        private void BtnLoginClient_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow(_userService, isAdmin: false);
            if (loginWindow.ShowDialog() == true)
            {
                var newVm = _mainVmFactory(loginWindow.AuthenticatedUser);
                var newMain = _mainWindowFactory(newVm);
                newMain.Show();
                this.Close();
            }
        }

        // выход / смена пользователя
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow(_userService, isAdmin: false,
                prefillPhone: "9158324405", prefillPassword: "281106");
            loginWindow.ShowDialog();

            if (loginWindow.AuthenticatedUser == null) return;

            // новая VM и новое окно — через фабрики
            var newVm = _mainVmFactory(loginWindow.AuthenticatedUser);
            var newMain = _mainWindowFactory(newVm);
            newMain.Show();
            this.Close();
        }

        #endregion
    }
}
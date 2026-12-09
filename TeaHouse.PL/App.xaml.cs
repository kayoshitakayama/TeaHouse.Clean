using Ninject;
using System;
using System.Windows;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.Factories;
using TeaHouse.Interfaces.Services;
using TeaHouse.Interfaces.DTO;
using TeaHouse.PL.ViewModels;

namespace TeaHouse.PL
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
            base.OnStartup(e);

            var kernel = new StandardKernel(new ServiceModule());

            var productService = kernel.Get<IProductService>();
            var orderService = kernel.Get<IOrderService>();
            var userService = kernel.Get<IUserService>();
            var categoryService = kernel.Get<ICategoryService>();
            var uowFactory = kernel.Get<IUnitOfWorkFactory>(); // <-- Получаем фабрику

            UserDto currentUser = userService.GetUserById(1);

            var mainViewModel = new MainViewModel(productService, orderService, userService, categoryService, currentUser);

            // Передаем фабрику и сервисы в окно
            var mainWindow = new MainWindow(mainViewModel, userService, uowFactory, productService, orderService, categoryService);
            mainWindow.Show();
        }
    }
}
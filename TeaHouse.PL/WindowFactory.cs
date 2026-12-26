using System;
using Microsoft.Extensions.DependencyInjection;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.ViewModels;
using TeaHouse.PL.Views;

namespace TeaHouse.PL
{
    // фабрика окон и ViewModel (окна не создают друг друга через new)
    public class WindowFactory
    {
        private readonly IServiceProvider _provider;

        public WindowFactory(IServiceProvider provider)
        {
            _provider = provider;
        }

        // MainViewModel под пользователя
        public MainViewModel CreateMainViewModel(UserDto user)
        {
            return new MainViewModel(
                _provider.GetRequiredService<IProductService>(),
                _provider.GetRequiredService<IOrderService>(),
                _provider.GetRequiredService<IUserService>(),
                _provider.GetRequiredService<ICategoryService>(),
                _provider.GetRequiredService<ICeremonyService>(),
                user);
        }

        // MainWindow
        public MainWindow CreateMainWindow(MainViewModel vm)
        {
            return new MainWindow(
                vm,
                _provider.GetRequiredService<IUserService>(),
                CreateMainViewModel,
                CreateMainWindow,
                CreateAdminWindow);
        }

        // AdminWindow
        public AdminWindow CreateAdminWindow()
        {
            return new AdminWindow(
                _provider.GetRequiredService<AdminViewModel>(),
                _provider.GetRequiredService<IUserService>(),
                CreateMainViewModel,
                CreateMainWindow);
        }
    }
}
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Configuration;
using System.Windows;
using System.Windows.Navigation;
using TeaHouse.BLL;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;
using TeaHouse.PL.Services;
using TeaHouse.PL.ViewModels;
using TeaHouse.PL.Views;

namespace TeaHouse.PL
{
    public partial class App : Application
    {
        // провайдер сервисов (как в лабе)
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
            base.OnStartup(e);

            // читаем строку подключения из App.config (PL)
            var connectionString = ConfigurationManager.ConnectionStrings["TeaHouseDbConnection"]?.ConnectionString;
            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Строка подключения 'TeaHouseDbConnection' не найдена в App.config.");

            // собираем контейнер
            var services = new ServiceCollection();

            services.AddDB(connectionString);
            services.AddBLLServices();


            // ViewModel'и и окна
            services.AddTransient<ReportViewModel>();
            services.AddTransient<AdminViewModel>();
            services.AddTransient<AdminWindow>();
            services.AddTransient<MainWindow>();

            ServiceProvider = services.BuildServiceProvider();

            // стартовый пользователь
            var userService = ServiceProvider.GetRequiredService<IUserService>();
            var currentUser = userService.GetUserById(1);

            // MainViewModel требует UserDto — создаём вручную через DI-сервисы
            var mainVm = new MainViewModel(
                ServiceProvider.GetRequiredService<IProductService>(),
                ServiceProvider.GetRequiredService<IOrderService>(),
                userService,
                ServiceProvider.GetRequiredService<ICategoryService>(),
                ServiceProvider.GetRequiredService<ICeremonyService>(),
                currentUser);

            // фабрики для переходов между окнами
            var windowFactory = new WindowFactory(ServiceProvider);
            var mainWindow = windowFactory.CreateMainWindow(mainVm);
            mainWindow.Show();
        }
    }
}
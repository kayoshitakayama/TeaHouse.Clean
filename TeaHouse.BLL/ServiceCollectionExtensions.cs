using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TeaHouse.BLL.Services;
using TeaHouse.DAL;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.Services;

namespace TeaHouse.BLL
{
    // расширения IServiceCollection: регистрация DAL и BLL (без привязки к конкретному DI-контейнеру)
    public static class ServiceCollectionExtensions
    {
        // регистрация контекста БД и UnitOfWork
        public static IServiceCollection AddDB(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<TeaHouseDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        // регистрация BLL-сервисов
        public static IServiceCollection AddBLLServices(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IReportExportService, ReportExportService>();
            services.AddScoped<ICeremonyService, CeremonyService>();

            return services;
        }
    }
}
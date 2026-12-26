using System;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.Interfaces
{
    // доступ ко всем репозиториям и сохранение изменений
    public interface IUnitOfWork : IDisposable
    {
        // репозиторий пользователей
        IUserRepository Users { get; }

        // репозиторий товаров
        IProductRepository Products { get; }

        // репозиторий заказов
        IOrderRepository Orders { get; }

        // репозиторий позиций заказов
        IOrderItemRepository OrderItems { get; }

        // репозиторий точек продаж
        ISalePointRepository SalePoints { get; }

        // репозиторий категорий
        ICategoryRepository Categories { get; }

        // репозиторий мастеров
        IMasterRepository Masters { get; }

        // репозиторий абонементов
        ISubscriptionRepository Subscriptions { get; }

        // репозиторий церемоний
        ICeremonyRepository Ceremonies { get; }

        // репозиторий расписаний церемоний
        ICeremonyScheduleRepository CeremonySchedules { get; }

        // репозиторий бронирований
        IBookingRepository Bookings { get; }

        // репозиторий отчётов
        IReportRepository Reports { get; }

        // сохранить изменения в БД
        void Save();
    }
}
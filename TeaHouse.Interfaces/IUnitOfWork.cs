using System;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IProductRepository Products { get; }
        IOrderRepository Orders { get; }
        IOrderItemRepository OrderItems { get; }
        ISalePointRepository SalePoints { get; } // Заменено
        ICategoryRepository Categories { get; }
        IMasterRepository Masters { get; }
        ISubscriptionRepository Subscriptions { get; }
        ICeremonyRepository Ceremonies { get; }
        ICeremonyScheduleRepository CeremonySchedules { get; }
        IBookingRepository Bookings { get; }
        IReportRepository Reports { get; }

        void Save();
    }
}
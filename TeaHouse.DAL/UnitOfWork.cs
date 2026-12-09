using System;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.Repositories;
using TeaHouse.DAL.Repositories;

namespace TeaHouse.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TeaHouseDbContext _db;

        private IUserRepository _users;
        private IProductRepository _products;
        private IOrderRepository _orders;
        private IOrderItemRepository _orderItems;
        private ISalePointRepository _salePoints;
        private ICategoryRepository _categories;
        private IMasterRepository _masters;
        private ISubscriptionRepository _subscriptions;
        private ICeremonyRepository _ceremonies;
        private ICeremonyScheduleRepository _ceremonySchedules;
        private IBookingRepository _bookings;
        private IReportRepository _reports;

        public UnitOfWork(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IUserRepository Users
        {
            get
            {
                if (_users == null) _users = new UserRepository(_db);
                return _users;
            }
        }

        public IProductRepository Products
        {
            get
            {
                if (_products == null) _products = new ProductRepository(_db);
                return _products;
            }
        }

        public IOrderRepository Orders
        {
            get
            {
                if (_orders == null) _orders = new OrderRepository(_db);
                return _orders;
            }
        }

        public IOrderItemRepository OrderItems
        {
            get
            {
                if (_orderItems == null) _orderItems = new OrderItemRepository(_db);
                return _orderItems;
            }
        }

        public ISalePointRepository SalePoints
        {
            get
            {
                if (_salePoints == null) _salePoints = new SalePointRepository(_db);
                return _salePoints;
            }
        }

        public ICategoryRepository Categories
        {
            get
            {
                if (_categories == null) _categories = new CategoryRepository(_db);
                return _categories;
            }
        }

        public IMasterRepository Masters
        {
            get
            {
                if (_masters == null) _masters = new MasterRepository(_db);
                return _masters;
            }
        }

        public ISubscriptionRepository Subscriptions
        {
            get
            {
                if (_subscriptions == null) _subscriptions = new SubscriptionRepository(_db);
                return _subscriptions;
            }
        }

        public ICeremonyRepository Ceremonies
        {
            get
            {
                if (_ceremonies == null) _ceremonies = new CeremonyRepository(_db);
                return _ceremonies;
            }
        }

        public ICeremonyScheduleRepository CeremonySchedules
        {
            get
            {
                if (_ceremonySchedules == null) _ceremonySchedules = new CeremonyScheduleRepository(_db);
                return _ceremonySchedules;
            }
        }

        public IBookingRepository Bookings
        {
            get
            {
                if (_bookings == null) _bookings = new BookingRepository(_db);
                return _bookings;
            }
        }

        public IReportRepository Reports
        {
            get
            {
                if (_reports == null) _reports = new ReportRepository(_db);
                return _reports;
            }
        }

        public void Save()
        {
            _db.SaveChanges();
        }

        public void Dispose()
        {
            _db?.Dispose();
        }
    }
}
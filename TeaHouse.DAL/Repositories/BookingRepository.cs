using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий бронирований
    public class BookingRepository : IBookingRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;

        // конструктор
        public BookingRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все брони
        public IEnumerable<Booking> GetAll() => _db.Bookings.ToList();

        // бронь по id
        public Booking GetById(int id) => _db.Bookings.Find(id);

        // добавить бронь
        public void Create(Booking item) => _db.Bookings.Add(item);

        // обновить бронь
        public void Update(Booking item) => _db.Entry(item).State = EntityState.Modified;

        // удалить бронь по id
        public void Delete(int id)
        {
            var entity = _db.Bookings.Find(id);
            if (entity != null) _db.Bookings.Remove(entity);
        }

        public List<Booking> GetByScheduleId(int scheduleId)
        {
            return _db.Bookings.Where(b => b.ScheduleId == scheduleId).ToList();
        }

        public List<Booking> GetByUserAndSchedule(int userId, int scheduleId)
        {
            return _db.Bookings
                .Where(b => b.UserId == userId && b.ScheduleId == scheduleId)
                .ToList();
        }

        public List<Booking> GetByUserId(int userId)
        {
            return _db.Bookings
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToList();
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly TeaHouseDbContext _db;

        public BookingRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Booking> GetAll() => _db.Bookings.ToList();
        public Booking GetById(int id) => _db.Bookings.Find(id);
        public void Create(Booking item) => _db.Bookings.Add(item);
        public void Update(Booking item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.Bookings.Find(id);
            if (entity != null) _db.Bookings.Remove(entity);
        }
    }
}
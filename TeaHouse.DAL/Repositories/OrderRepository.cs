using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly TeaHouseDbContext _db;

        public OrderRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Order> GetAll() => _db.Orders.ToList();
        public Order GetById(int id) => _db.Orders.Find(id);
        public void Create(Order item) => _db.Orders.Add(item);
        public void Update(Order item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.Orders.Find(id);
            if (entity != null) _db.Orders.Remove(entity);
        }

        public List<Order> GetByUserId(int userId)
        {
            return _db.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();
        }
    }
}
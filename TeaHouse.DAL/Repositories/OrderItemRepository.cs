using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly TeaHouseDbContext _db;

        public OrderItemRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<OrderItem> GetAll() => _db.OrderItems.ToList();
        public OrderItem GetById(int id) => _db.OrderItems.Find(id);
        public void Create(OrderItem item) => _db.OrderItems.Add(item);
        public void Update(OrderItem item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.OrderItems.Find(id);
            if (entity != null) _db.OrderItems.Remove(entity);
        }
    }
}
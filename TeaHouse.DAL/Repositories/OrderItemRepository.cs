using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий позиций заказов
    public class OrderItemRepository : IOrderItemRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;

        // конструктор
        public OrderItemRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все позиции заказов
        public IEnumerable<OrderItem> GetAll() => _db.OrderItems.ToList();

        // позиция по id
        public OrderItem GetById(int id) => _db.OrderItems.Find(id);

        // добавить позицию
        public void Create(OrderItem item) => _db.OrderItems.Add(item);

        // обновить позицию
        public void Update(OrderItem item) => _db.Entry(item).State = EntityState.Modified;

        // удалить позицию по id
        public void Delete(int id)
        {
            var entity = _db.OrderItems.Find(id);
            if (entity != null) _db.OrderItems.Remove(entity);
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий заказов
    public class OrderRepository : IOrderRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;

        // конструктор
        public OrderRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все заказы
        public IEnumerable<Order> GetAll() => _db.Orders.ToList();

        // заказ по id
        public Order GetById(int id) => _db.Orders.Find(id);

        // добавить заказ
        public void Create(Order item) => _db.Orders.Add(item);

        // обновить заказ
        public void Update(Order item) => _db.Entry(item).State = EntityState.Modified;

        // удалить заказ по id
        public void Delete(int id)
        {
            var entity = _db.Orders.Find(id);
            if (entity != null) _db.Orders.Remove(entity);
        }

        // заказы пользователя, новые сверху
        public List<Order> GetByUserId(int userId)
        {
            return _db.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();
        }
    }
}
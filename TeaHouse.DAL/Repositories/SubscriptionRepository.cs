using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий абонементов
    public class SubscriptionRepository : ISubscriptionRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;
        public SubscriptionRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все абонементы
        public IEnumerable<Subscription> GetAll() => _db.Subscriptions.ToList();

        // абонемент по id
        public Subscription GetById(int id) => _db.Subscriptions.Find(id);

        // добавить абонемент
        public void Create(Subscription item) => _db.Subscriptions.Add(item);

        // обновить абонемент
        public void Update(Subscription item) => _db.Entry(item).State = EntityState.Modified;

        // удалить абонемент по id
        public void Delete(int id)
        {
            var entity = _db.Subscriptions.Find(id);
            if (entity != null) _db.Subscriptions.Remove(entity);
        }
    }
}
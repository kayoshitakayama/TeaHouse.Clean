using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly TeaHouseDbContext _db;

        public SubscriptionRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Subscription> GetAll() => _db.Subscriptions.ToList();
        public Subscription GetById(int id) => _db.Subscriptions.Find(id);
        public void Create(Subscription item) => _db.Subscriptions.Add(item);
        public void Update(Subscription item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.Subscriptions.Find(id);
            if (entity != null) _db.Subscriptions.Remove(entity);
        }
    }
}
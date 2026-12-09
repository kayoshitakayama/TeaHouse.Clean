using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class SalePointRepository : ISalePointRepository
    {
        private readonly TeaHouseDbContext _db;

        public SalePointRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<SalePoint> GetAll() => _db.SalePoints.ToList();
        public SalePoint GetById(int id) => _db.SalePoints.Find(id);
        public void Create(SalePoint item) => _db.SalePoints.Add(item);
        public void Update(SalePoint item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.SalePoints.Find(id);
            if (entity != null) _db.SalePoints.Remove(entity);
        }
    }
}
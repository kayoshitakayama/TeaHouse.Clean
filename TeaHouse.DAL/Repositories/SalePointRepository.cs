using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий точек продаж
    public class SalePointRepository : ISalePointRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;

        public SalePointRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все точки продаж
        public IEnumerable<SalePoint> GetAll() => _db.SalePoints.ToList();

        // точка по id
        public SalePoint GetById(int id) => _db.SalePoints.Find(id);

        // добавить точку
        public void Create(SalePoint item) => _db.SalePoints.Add(item);

        // обновить точку
        public void Update(SalePoint item) => _db.Entry(item).State = EntityState.Modified;

        // удалить точку по id
        public void Delete(int id)
        {
            var entity = _db.SalePoints.Find(id);
            if (entity != null) _db.SalePoints.Remove(entity);
        }
    }
}
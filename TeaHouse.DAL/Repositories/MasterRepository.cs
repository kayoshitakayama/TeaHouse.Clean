using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class MasterRepository : IMasterRepository
    {
        private readonly TeaHouseDbContext _db;

        public MasterRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Master> GetAll() => _db.Masters.ToList();
        public Master GetById(int id) => _db.Masters.Find(id);
        public void Create(Master item) => _db.Masters.Add(item);
        public void Update(Master item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.Masters.Find(id);
            if (entity != null) _db.Masters.Remove(entity);
        }
    }
}
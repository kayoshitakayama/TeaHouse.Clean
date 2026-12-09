using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class CeremonyRepository : ICeremonyRepository
    {
        private readonly TeaHouseDbContext _db;

        public CeremonyRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Ceremony> GetAll() => _db.Ceremonies.ToList();
        public Ceremony GetById(int id) => _db.Ceremonies.Find(id);
        public void Create(Ceremony item) => _db.Ceremonies.Add(item);
        public void Update(Ceremony item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.Ceremonies.Find(id);
            if (entity != null) _db.Ceremonies.Remove(entity);
        }
    }
}
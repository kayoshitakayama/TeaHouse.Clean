using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий церемоний
    public class CeremonyRepository : ICeremonyRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;

        // конструктор
        public CeremonyRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все церемонии
        public IEnumerable<Ceremony> GetAll() => _db.Ceremonies.ToList();

        // церемония по id
        public Ceremony GetById(int id) => _db.Ceremonies.Find(id);

        // добавить церемонию
        public void Create(Ceremony item) => _db.Ceremonies.Add(item);

        // обновить церемонию
        public void Update(Ceremony item) => _db.Entry(item).State = EntityState.Modified;

        // удалить церемонию по id
        public void Delete(int id)
        {
            var entity = _db.Ceremonies.Find(id);
            if (entity != null) _db.Ceremonies.Remove(entity);
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий мастеров
    public class MasterRepository : IMasterRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;

        // конструктор
        public MasterRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все мастера
        public IEnumerable<Master> GetAll() => _db.Masters.ToList();

        // мастер по id
        public Master GetById(int id) => _db.Masters.Find(id);

        // добавить мастера
        public void Create(Master item) => _db.Masters.Add(item);

        // обновить мастера
        public void Update(Master item) => _db.Entry(item).State = EntityState.Modified;

        // удалить мастера по id
        public void Delete(int id)
        {
            var entity = _db.Masters.Find(id);
            if (entity != null) _db.Masters.Remove(entity);
        }
    }
}
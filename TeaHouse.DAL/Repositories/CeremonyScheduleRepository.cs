using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class CeremonyScheduleRepository : ICeremonyScheduleRepository
    {
        private readonly TeaHouseDbContext _db;

        public CeremonyScheduleRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<CeremonySchedule> GetAll() => _db.CeremonySchedules.ToList();
        public CeremonySchedule GetById(int id) => _db.CeremonySchedules.Find(id);
        public void Create(CeremonySchedule item) => _db.CeremonySchedules.Add(item);
        public void Update(CeremonySchedule item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.CeremonySchedules.Find(id);
            if (entity != null) _db.CeremonySchedules.Remove(entity);
        }
    }
}
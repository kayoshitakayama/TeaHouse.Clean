using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий расписаний церемоний
    public class CeremonyScheduleRepository : ICeremonyScheduleRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;

        // конструктор
        public CeremonyScheduleRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все расписания
        public IEnumerable<CeremonySchedule> GetAll() => _db.CeremonySchedules.ToList();

        // расписание по id
        public CeremonySchedule GetById(int id) => _db.CeremonySchedules.Find(id);

        // добавить расписание
        public void Create(CeremonySchedule item) => _db.CeremonySchedules.Add(item);

        // обновить расписание
        public void Update(CeremonySchedule item) => _db.Entry(item).State = EntityState.Modified;

        // удалить расписание по id
        public void Delete(int id)
        {
            var entity = _db.CeremonySchedules.Find(id);
            if (entity != null) _db.CeremonySchedules.Remove(entity);
        }

        public List<CeremonySchedule> GetInPeriod(DateTime fromDate, DateTime toDateExclusive)
        {
            return _db.CeremonySchedules
                .Where(s => s.StartDatetime >= fromDate && s.StartDatetime < toDateExclusive)
                .ToList();
        }
    }
}
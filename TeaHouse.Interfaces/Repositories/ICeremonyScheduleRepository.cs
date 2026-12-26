using System;
using System.Collections.Generic;
using TeaHouse.Domain.Entities;

namespace TeaHouse.Interfaces.Repositories
{
    // репозиторий расписаний церемоний 
    public interface ICeremonyScheduleRepository : IRepository<CeremonySchedule>
    {
        List<CeremonySchedule> GetInPeriod(DateTime fromDate, DateTime toDateExclusive);
    }
}
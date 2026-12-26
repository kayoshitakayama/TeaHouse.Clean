using System.Collections.Generic;
using TeaHouse.Domain.Entities;

namespace TeaHouse.Interfaces.Repositories
{
    // репозиторий бронирований
    public interface IBookingRepository : IRepository<Booking>
    {
        List<Booking> GetByScheduleId(int scheduleId);
        List<Booking> GetByUserAndSchedule(int userId, int scheduleId);
        List<Booking> GetByUserId(int userId);
    }
}
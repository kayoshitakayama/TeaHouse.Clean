using System;
using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    public interface ICeremonyService
    {
        // получить все мероприятия на 2 недели (текущая и следующая), сгруппированные по дням
        List<EventDayDto> GetTwoWeekSchedule();

        // записать пользователя на расписание
        void BookSchedule(int userId, int scheduleId);

        // просмотр записей в профиле
        List<UserBookingDto> GetUserBookings(int userId);
    }
}
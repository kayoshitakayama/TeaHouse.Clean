using System;
using System.Collections.Generic;
using System.Linq;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;

namespace TeaHouse.BLL.Services
{
    public class CeremonyService : ICeremonyService
    {
        private readonly IUnitOfWork _uow;

        public CeremonyService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public List<EventDayDto> GetTwoWeekSchedule()
        {
            // текущая неделя: Пн-Вс
            var today = DateTime.Today;
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime monday = today.AddDays(-diff);
            DateTime end = monday.AddDays(14); // 2 недели

            var schedules = _uow.CeremonySchedules.GetInPeriod(monday, end);
            var masters = _uow.Masters.GetAll().ToDictionary(m => m.Id, m => m.FullName);
            var points = _uow.SalePoints.GetAll().ToDictionary(p => p.Id, p => p.Address);
            var ceremonies = _uow.Ceremonies.GetAll().ToDictionary(c => c.Id);

            var result = new List<EventDayDto>();

            for (int i = 0; i < 14; i++)
            {
                var day = monday.AddDays(i);
                var dayDto = new EventDayDto
                {
                    Date = day,
                    DayTitle = day.ToString("dd.MM ddd", new System.Globalization.CultureInfo("ru-RU")),
                    IsPast = day < DateTime.Today,
                    Events = schedules
                        .Where(s => s.StartDatetime.Date == day)
                        .OrderBy(s => s.StartDatetime)
                        .Select(s =>
                        {
                            ceremonies.TryGetValue(s.CeremonyId, out var cer);
                            masters.TryGetValue(s.MasterId, out var masterName);
                            points.TryGetValue(s.SalePointId, out var address);

                            return new EventScheduleItemDto
                            {
                                ScheduleId = s.Id,
                                CeremonyId = s.CeremonyId,
                                CeremonyName = cer != null ? cer.Name : "",
                                CeremonyType = cer != null ? cer.Type : "",
                                Duration = cer != null ? cer.Duration : 0,
                                Price = cer != null ? cer.Price : 0,
                                Description = cer != null ? cer.Description : "",
                                Status = s.Status,
                                StartDatetime = s.StartDatetime,
                                MaxParticipants = s.MaxParticipants,
                                CurrentParticipants = s.CurrentParticipants,
                                MasterId = s.MasterId,
                                SalePointId = s.SalePointId,
                                MasterName = masterName,
                                SalePointAddress = address,
                                IsPast = day < DateTime.Today || s.StartDatetime < DateTime.Now
                            };
                        })
                        .ToList()
                };

                result.Add(dayDto);
            }

            return result;
        }

        public void BookSchedule(int userId, int scheduleId)
        {
            var schedule = _uow.CeremonySchedules.GetById(scheduleId);
            if (schedule == null) throw new Exception("Мероприятие не найдено");

            if (schedule.StartDatetime < DateTime.Now)
                throw new Exception("Мероприятие уже проведено");

            if (schedule.CurrentParticipants >= schedule.MaxParticipants)
                throw new Exception("Свободных мест нет");

            // проверка дублирования записи
            var existing = _uow.Bookings.GetByUserAndSchedule(userId, scheduleId)
                .FirstOrDefault(b => b.Status != "cancelled");
            if (existing != null)
                throw new Exception("Вы уже записаны на это мероприятие");

            var booking = new Booking
            {
                UserId = userId,
                ScheduleId = scheduleId,
                BookingType = "Ceremony",
                Status = "active",
                CreatedAt = DateTime.Now
            };

            _uow.Bookings.Create(booking);

            schedule.CurrentParticipants += 1;
            _uow.CeremonySchedules.Update(schedule);

            _uow.Save();
        }

        public List<UserBookingDto> GetUserBookings(int userId)
        {
            var bookings = _uow.Bookings.GetByUserId(userId);
            var schedules = _uow.CeremonySchedules.GetAll().ToDictionary(s => s.Id);
            var ceremonies = _uow.Ceremonies.GetAll().ToDictionary(c => c.Id);
            var masters = _uow.Masters.GetAll().ToDictionary(m => m.Id, m => m.FullName);
            var points = _uow.SalePoints.GetAll().ToDictionary(p => p.Id, p => p.Address);

            var result = new List<UserBookingDto>();

            foreach (var b in bookings)
            {
                if (!schedules.TryGetValue(b.ScheduleId, out var schedule)) continue;
                ceremonies.TryGetValue(schedule.CeremonyId, out var ceremony);
                masters.TryGetValue(schedule.MasterId, out var masterName);
                points.TryGetValue(schedule.SalePointId, out var address);

                string statusText;
                if (schedule.StartDatetime < DateTime.Now || schedule.Status == "Проведено")
                    statusText = "Проведено";
                else if (schedule.Status == "Отменено" || b.Status == "cancelled")
                    statusText = "Отменено";
                else
                    statusText = "Запланировано";

                result.Add(new UserBookingDto
                {
                    BookingId = b.Id,
                    ScheduleId = b.ScheduleId,
                    CeremonyName = ceremony != null ? ceremony.Name : "",
                    CeremonyType = ceremony != null ? ceremony.Type : "",
                    StartDatetime = schedule.StartDatetime,
                    MasterName = masterName,
                    SalePointAddress = address,
                    Status = b.Status,
                    StatusText = statusText,
                    Price = ceremony != null ? ceremony.Price : 0m,
                    IsPast = schedule.StartDatetime < DateTime.Now
                });
            }

            // сортировка: от самых будущих к прошедшим (убывание по дате)
            return result.OrderByDescending(r => r.StartDatetime).ToList();
        }
    }
}
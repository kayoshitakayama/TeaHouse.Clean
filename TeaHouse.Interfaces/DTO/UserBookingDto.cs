using System;

namespace TeaHouse.Interfaces.DTO
{
    // запись пользователя на мероприятие для профиля
    public class UserBookingDto
    {
        public int BookingId { get; set; }
        public int ScheduleId { get; set; }
        public string CeremonyName { get; set; }
        public string CeremonyType { get; set; }
        public DateTime StartDatetime { get; set; }
        public string MasterName { get; set; }
        public string SalePointAddress { get; set; }
        public string Status { get; set; }
        public string StatusText { get; set; }
        public decimal Price { get; set; }
        public bool IsPast { get; set; }
    }
}
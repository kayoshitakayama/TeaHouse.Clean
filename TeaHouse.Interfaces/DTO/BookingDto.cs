using System;

namespace TeaHouse.Interfaces.DTO
{
    // DTO для передачи данных о бронировании
    public class BookingDto
    {
        // id брони
        public int Id { get; set; }

        // id пользователя
        public int UserId { get; set; }

        // id расписания
        public int ScheduleId { get; set; }

        // id абонемента, может быть null
        public int? SubscriptionId { get; set; }

        // тип бронирования
        public string BookingType { get; set; }

        // статус брони
        public string Status { get; set; }

        // дата создания
        public DateTime CreatedAt { get; set; }
    }
}
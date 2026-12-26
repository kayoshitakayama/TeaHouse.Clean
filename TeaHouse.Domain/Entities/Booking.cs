using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaHouse.Domain.Entities
{
    // сущность бронирования церемонии
    [Table("bookings")]
    public class Booking
    {
        // первичный ключ
        public int Id { get; set; }

        // id пользователя, который записался
        public int UserId { get; set; }

        // id расписания церемонии
        public int ScheduleId { get; set; }

        // id абонемента, может быть null если бронь без абонемента
        public int? SubscriptionId { get; set; }

        // тип бронирования
        public string BookingType { get; set; }

        // статус брони (active, cancelled и т.п.)
        public string Status { get; set; }

        // дата создания брони
        public DateTime CreatedAt { get; set; }

        // навигация на пользователя
        public virtual User User { get; set; }

        // навигация на расписание
        public virtual CeremonySchedule Schedule { get; set; }

        // навигация на абонемент (может быть null)
        public virtual Subscription Subscription { get; set; }
    }
}
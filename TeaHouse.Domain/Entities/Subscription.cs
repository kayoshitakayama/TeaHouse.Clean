using System;
using System.Collections.Generic;

namespace TeaHouse.Domain.Entities
{
    // абонемент пользователя на посещение церемоний
    public class Subscription
    {
        // первичный ключ
        public int Id { get; set; }

        // id владельца абонемента
        public int UserId { get; set; }

        // дата начала действия
        public DateTime StartDate { get; set; }

        // дата окончания действия
        public DateTime EndDate { get; set; }

        // всего посещений по абонементу
        public int TotalVisits { get; set; }

        // сколько посещений осталось
        public int RemainingVisits { get; set; }

        // статус абонемента
        public string Status { get; set; }

        // навигация на пользователя
        public virtual User User { get; set; }

        // брони по этому абонементу
        public virtual ICollection<Booking> Bookings { get; set; }
    }
}
using System;
using System.Collections.Generic;

namespace TeaHouse.Domain.Entities
{
    // расписание конкретной церемонии (когда и где проводится)
    public class CeremonySchedule
    {
        // первичный ключ
        public int Id { get; set; }

        // id церемонии
        public int CeremonyId { get; set; }

        // id точки продаж, где проходит
        public int SalePointId { get; set; }

        // id мастера, который проводит
        public int MasterId { get; set; }

        // дата и время начала
        public DateTime StartDatetime { get; set; }

        // максимум участников
        public int MaxParticipants { get; set; }

        // сколько уже записалось
        public int CurrentParticipants { get; set; }

        // статус расписания
        public string Status { get; set; }

        // навигация на церемонию
        public virtual Ceremony Ceremony { get; set; }

        // навигация на точку продаж
        public virtual SalePoint SalePoint { get; set; }

        // навигация на мастера
        public virtual Master Master { get; set; }

        // брони на это расписание
        public virtual ICollection<Booking> Bookings { get; set; }
    }
}
using System;
using System.Collections.Generic;

namespace TeaHouse.Interfaces.DTO
{
    // элемент расписания мероприятия для вкладки "Мероприятия"
    public class EventScheduleItemDto
    {
        public int ScheduleId { get; set; }
        public int CeremonyId { get; set; }
        public string CeremonyName { get; set; }
        public string CeremonyType { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public DateTime StartDatetime { get; set; }

        public int MaxParticipants { get; set; }
        public int CurrentParticipants { get; set; }
        public int FreePlaces => MaxParticipants - CurrentParticipants;

        public string MasterName { get; set; }
        public string SalePointAddress { get; set; }

        public int MasterId { get; set; }
        public int SalePointId { get; set; }

        // true, если дата уже прошла
        public bool IsPast { get; set; }

        public List<BookingDto> Bookings { get; set; } = new List<BookingDto>();
    }
}
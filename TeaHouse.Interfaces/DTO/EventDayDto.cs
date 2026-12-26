using System;
using System.Collections.Generic;

namespace TeaHouse.Interfaces.DTO
{
    // один блок дня в сетке 2x7
    public class EventDayDto
    {
        public DateTime Date { get; set; }
        public string DayTitle { get; set; }   // "26.12 Сб"
        public bool IsPast { get; set; }
        public List<EventScheduleItemDto> Events { get; set; } = new List<EventScheduleItemDto>();
    }
}
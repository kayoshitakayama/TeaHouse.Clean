using System;

namespace TeaHouse.Interfaces.DTO
{
    // DTO расписания церемонии
    public class CeremonyScheduleDto
    {
        // id расписания
        public int Id { get; set; }

        // id церемонии
        public int CeremonyId { get; set; }

        // id точки продаж
        public int SalePointId { get; set; }

        // id мастера
        public int MasterId { get; set; }

        // дата и время начала
        public DateTime StartDatetime { get; set; }

        // максимум участников
        public int MaxParticipants { get; set; }

        // текущее число участников
        public int CurrentParticipants { get; set; }

        // статус
        public string Status { get; set; }
    }
}
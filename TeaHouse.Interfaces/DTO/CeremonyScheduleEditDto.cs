using System;

namespace TeaHouse.Interfaces.DTO
{
    public class CeremonyScheduleEditDto
    {
        public int Id { get; set; }
        public int CeremonyId { get; set; }
        public int MasterId { get; set; }
        public int SalePointId { get; set; }
        public DateTime StartDatetime { get; set; }
        public int MaxParticipants { get; set; }
        public int CurrentParticipants { get; set; }
        public string Status { get; set; }
        public decimal Price { get; set; }
    }
}
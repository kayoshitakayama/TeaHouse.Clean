using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeaHouse.Interfaces.DTO
{
    public class CeremonyScheduleDto
    {
        public int Id { get; set; }
        public int CeremonyId { get; set; }
        public int SalePointId { get; set; }
        public int MasterId { get; set; }
        public DateTime StartDatetime { get; set; }
        public int MaxParticipants { get; set; }
        public int CurrentParticipants { get; set; }
        public string Status { get; set; }
    }
}
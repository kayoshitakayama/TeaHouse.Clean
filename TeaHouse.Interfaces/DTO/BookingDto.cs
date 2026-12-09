using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeaHouse.Interfaces.DTO
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ScheduleId { get; set; }
        public int? SubscriptionId { get; set; }
        public string BookingType { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

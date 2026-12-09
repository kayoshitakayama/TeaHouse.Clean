using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaHouse.Domain.Entities
{
    [Table("subscriptions")]
    public class Subscription
    {
        [Key]
        [Column("id_subscription")]
        public int Id { get; set; }

        [Column("id_user")]
        public int UserId { get; set; }

        [Column("start_date")]
        public DateTime StartDate { get; set; }

        [Column("end_date")]
        public DateTime EndDate { get; set; }

        [Column("total_visits")]
        public int TotalVisits { get; set; }

        [Column("remaining_visits")]
        public int RemainingVisits { get; set; }

        [Column("status")]
        public string Status { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }
    }
}
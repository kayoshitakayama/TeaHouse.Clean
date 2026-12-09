using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaHouse.Domain.Entities
{
    [Table("bookings")]
    public class Booking
    {
        [Key]
        [Column("id_booking")]
        public int Id { get; set; }

        [Column("id_user")]
        public int UserId { get; set; }

        [Column("id_schedule")]
        public int ScheduleId { get; set; }

        [Column("id_subscription")]
        public int? SubscriptionId { get; set; } // Может быть null

        [Column("booking_type")]
        public string BookingType { get; set; }

        [Column("status")]
        public string Status { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("ScheduleId")]
        public virtual CeremonySchedule Schedule { get; set; }

        [ForeignKey("SubscriptionId")]
        public virtual Subscription Subscription { get; set; }
    }
}
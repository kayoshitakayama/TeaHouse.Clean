using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaHouse.Domain.Entities
{
    [Table("ceremony_schedules")]
    public class CeremonySchedule
    {
        [Key]
        [Column("id_schedule")]
        public int Id { get; set; }

        [Column("id_ceremony")]
        public int CeremonyId { get; set; }

        [Column("id_sale_point")]
        public int SalePointId { get; set; }

        [Column("id_master")]
        public int MasterId { get; set; }

        [Column("start_datetime")]
        public DateTime StartDatetime { get; set; }

        [Column("max_participants")]
        public int MaxParticipants { get; set; }

        [Column("current_participants")]
        public int CurrentParticipants { get; set; }

        [Column("status")]
        public string Status { get; set; }

        [ForeignKey("CeremonyId")]
        public virtual Ceremony Ceremony { get; set; }

        [ForeignKey("SalePointId")]
        public virtual SalePoint SalePoint { get; set; }

        [ForeignKey("MasterId")]
        public virtual Master Master { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }
    }
}
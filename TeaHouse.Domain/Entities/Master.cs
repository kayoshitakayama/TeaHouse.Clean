using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaHouse.Domain.Entities
{
    [Table("masters")]
    public class Master
    {
        [Key]
        [Column("id_master")]
        public int Id { get; set; }

        [Column("full_name")]
        public string FullName { get; set; }

        [Column("phone")]
        public string Phone { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("hire_date")]
        public DateTime? HireDate { get; set; }

        public virtual ICollection<CeremonySchedule> CeremonySchedules { get; set; }
    }
}
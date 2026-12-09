using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaHouse.Domain.Entities
{
    [Table("users")]
    public class User
    {
        [Column("id_user")]
        public int Id { get; set; }

        [Column("phone")]
        public string Phone { get; set; }

        [Column("password")]
        public string Password { get; set; }

        [Column("role")]
        public string Role { get; set; }

        [Column("full_name")]
        public string FullName { get; set; }

        [Column("registration_date")]
        public DateTime RegistrationDate { get; set; }
    }
}

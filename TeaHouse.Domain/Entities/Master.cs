using System;
using System.Collections.Generic;

namespace TeaHouse.Domain.Entities
{
    // мастер, проводящий церемонии
    public class Master
    {
        // первичный ключ
        public int Id { get; set; }

        // ФИО мастера
        public string FullName { get; set; }

        // телефон мастера
        public string Phone { get; set; }

        // работает ли мастер сейчас
        public bool IsActive { get; set; }

        // дата приёма на работу, может быть null
        public DateTime? HireDate { get; set; }

        // расписания, которые ведёт мастер
        public virtual ICollection<CeremonySchedule> CeremonySchedules { get; set; }
    }
}
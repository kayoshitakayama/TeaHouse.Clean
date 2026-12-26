using System.Collections.Generic;

namespace TeaHouse.Domain.Entities
{
    // сущность чайной церемонии
    public class Ceremony
    {
        // первичный ключ
        public int Id { get; set; }

        // название церемонии
        public string Name { get; set; }

        // описание церемонии
        public string Description { get; set; }

        // длительность в минутах
        public int Duration { get; set; }

        // стоимость церемонии
        public decimal Price { get; set; }

        // тип мероприятия (Церемония, Мастер-класс, Лекция)
        public string Type { get; set; }

        // статус (active, archived и т.п.)
        public string Status { get; set; }

        // расписания этой церемонии
        public virtual ICollection<CeremonySchedule> CeremonySchedules { get; set; }
    }
}
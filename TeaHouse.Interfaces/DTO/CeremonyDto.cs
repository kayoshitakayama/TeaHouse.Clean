namespace TeaHouse.Interfaces.DTO
{
    // DTO чайной церемонии
    public class CeremonyDto
    {
        // id церемонии
        public int Id { get; set; }

        // название
        public string Name { get; set; }

        // описание
        public string Description { get; set; }

        // длительность в минутах
        public int Duration { get; set; }

        // стоимость
        public decimal Price { get; set; }

        // статус
        public string Status { get; set; }

        //тип мероприятия
        public string Type { get; set; }
    }
}
using System.Collections.Generic;
namespace TeaHouse.Domain.Entities
{
    // точка продаж 
    public class SalePoint
    {
        // первичный ключ
        public int Id { get; set; }

        // название точки
        public string Name { get; set; }

        // адрес точки
        public string Address { get; set; }

        // работает ли точка
        public bool IsActive { get; set; }

        // заказы, привязанные к точке
        public virtual ICollection<Order> Orders { get; set; }

        // расписания церемоний в этой точке
        public virtual ICollection<CeremonySchedule> CeremonySchedules { get; set; }
    }
}
using System;

namespace TeaHouse.Interfaces.DTO
{
    // DTO мастера церемоний
    public class MasterDto
    {
        // id мастера
        public int Id { get; set; }

        // ФИО
        public string FullName { get; set; }

        // телефон
        public string Phone { get; set; }

        // активен ли мастер
        public bool IsActive { get; set; }

        // дата приёма на работу, может быть null
        public DateTime? HireDate { get; set; }
    }
}
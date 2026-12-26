using System;

namespace TeaHouse.Interfaces.DTO
{
    // DTO абонемента
    public class SubscriptionDto
    {
        // id абонемента
        public int Id { get; set; }

        // id пользователя
        public int UserId { get; set; }

        // дата начала
        public DateTime StartDate { get; set; }

        // дата окончания
        public DateTime EndDate { get; set; }

        // всего посещений
        public int TotalVisits { get; set; }

        // осталось посещений
        public int RemainingVisits { get; set; }

        // статус абонемента
        public string Status { get; set; }
    }
}
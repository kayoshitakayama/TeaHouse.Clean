using System;
using System.Collections.Generic;

namespace TeaHouse.Interfaces.DTO
{
    // DTO отчёта по среднему чеку за период
    public class AverageCheckReportDto
    {
        // начало периода
        public DateTime DateFrom { get; set; }

        // конец периода
        public DateTime DateTo { get; set; }

        // сумма всех заказов за период
        public decimal TotalCost { get; set; }

        // количество заказов
        public int OrdersCount { get; set; }

        // средний чек = TotalCost / OrdersCount
        public decimal AverageCheck { get; set; }

        // список заказов с выручкой
        public List<OrderRevenueDto> Orders { get; set; } = new List<OrderRevenueDto>();
    }
}
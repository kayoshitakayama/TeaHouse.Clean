using System;
using System.Collections.Generic;

namespace TeaHouse.Interfaces.DTO
{
    public class AverageCheckReportDto
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public decimal TotalCost { get; set; }      // сумма всех заказов (по TotalCost)
        public int OrdersCount { get; set; }
        public decimal AverageCheck { get; set; }   // TotalCost / OrdersCount
        public List<OrderRevenueDto> Orders { get; set; } = new List<OrderRevenueDto>();
    }
}
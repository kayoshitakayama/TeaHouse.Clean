using System;
using System.Collections.Generic;

namespace TeaHouse.Interfaces.DTO
{
    public class RevenueReportDto
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public decimal TotalRevenue { get; set; }
        public int OrdersCount { get; set; }
        public List<OrderRevenueDto> Orders { get; set; } = new List<OrderRevenueDto>();
        public List<ChartPointDto> ChartPoints { get; set; } = new List<ChartPointDto>();
    }

    public class OrderRevenueDto
    {
        public int OrderId { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Revenue { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ChartPointDto
    {
        public string Label { get; set; }
        public decimal Revenue { get; set; }
    }
}
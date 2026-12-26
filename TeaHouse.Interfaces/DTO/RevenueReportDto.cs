using System;
using System.Collections.Generic;

namespace TeaHouse.Interfaces.DTO
{
    // DTO отчёта по выручке за период
    public class RevenueReportDto
    {
        // начало периода
        public DateTime DateFrom { get; set; }

        // конец периода
        public DateTime DateTo { get; set; }

        // общая выручка
        public decimal TotalRevenue { get; set; }

        // количество заказов
        public int OrdersCount { get; set; }

        // список заказов с выручкой
        public List<OrderRevenueDto> Orders { get; set; } = new List<OrderRevenueDto>();

        // точки для графика
        public List<ChartPointDto> ChartPoints { get; set; } = new List<ChartPointDto>();
    }

    // DTO заказа с рассчитанной выручкой
    public class OrderRevenueDto
    {
        // id заказа
        public int OrderId { get; set; }

        // сумма заказа
        public decimal TotalCost { get; set; }

        // выручка по заказу
        public decimal Revenue { get; set; }

        // дата создания
        public DateTime CreatedAt { get; set; }
    }

    // DTO точки графика (подпись + значение)
    public class ChartPointDto
    {
        // подпись точки (дата/категория)
        public string Label { get; set; }

        // значение выручки
        public decimal Revenue { get; set; }
    }
}
namespace TeaHouse.Interfaces.DTO
{
    // DTO элемента списка отчётов (тип отчёта для меню)
    public class ReportItemDto
    {
        // заголовок отчёта
        public string Title { get; set; }

        // описание отчёта
        public string Description { get; set; }

        // тип отчёта (revenue, averageCheck и т.п.)
        public string ReportType { get; set; }
    }
}
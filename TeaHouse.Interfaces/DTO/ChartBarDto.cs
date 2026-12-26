namespace TeaHouse.Interfaces.DTO
{
    // DTO столбца диаграммы выручки
    public class ChartBarDto
    {
        // подпись столбца (например, дата или название)
        public string Label { get; set; }

        // выручка
        public decimal Revenue { get; set; }

        // высота столбца для отрисовки (UI-свойство, спорно для DTO)
        public double BarHeight { get; set; }
    }
}
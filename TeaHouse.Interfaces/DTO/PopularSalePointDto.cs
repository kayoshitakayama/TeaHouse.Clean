namespace TeaHouse.Interfaces.DTO
{
    // DTO популярной точки продаж для отчёта
    public class PopularSalePointDto
    {
        // id точки продаж
        public int SalePointId { get; set; }

        // название точки
        public string Name { get; set; }

        // адрес точки
        public string Address { get; set; }

        // количество заказов в этой точке
        public int OrdersCount { get; set; }
    }
}
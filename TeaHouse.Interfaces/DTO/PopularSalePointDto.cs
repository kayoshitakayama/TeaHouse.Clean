namespace TeaHouse.Interfaces.DTO
{
    public class PopularSalePointDto
    {
        public int SalePointId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int OrdersCount { get; set; }
    }
}
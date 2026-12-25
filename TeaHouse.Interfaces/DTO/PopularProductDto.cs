namespace TeaHouse.Interfaces.DTO
{
    public class PopularProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public decimal Price { get; set; }
        public int PurchaseCount { get; set; }
    }
}
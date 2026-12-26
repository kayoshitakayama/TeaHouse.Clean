namespace TeaHouse.Interfaces.DTO
{
    // DTO позиции заказа
    public class OrderItemDto
    {
        // id товара
        public int ProductId { get; set; }

        // количество
        public int Quantity { get; set; }

        // цена на момент заказа
        public decimal Price { get; set; }

        // название товара (для отображения)
        public string ProductName { get; set; }
    }
}
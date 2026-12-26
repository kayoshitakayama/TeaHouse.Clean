namespace TeaHouse.Interfaces.DTO
{
    // DTO популярного товара для отчёта
    public class PopularProductDto
    {
        // id товара
        public int ProductId { get; set; }

        // название товара
        public string Name { get; set; }

        // название категории
        public string CategoryName { get; set; }

        // цена
        public decimal Price { get; set; }

        // сколько раз купили
        public int PurchaseCount { get; set; }
    }
}
namespace TeaHouse.Domain.Entities
{
    // позиция заказа (один товар в заказе)
    public class OrderItem
    {
        // первичный ключ
        public int Id { get; set; }

        // id заказа
        public int OrderId { get; set; }

        // id товара
        public int ProductId { get; set; }

        // количество единиц товара
        public int Quantity { get; set; }

        // цена на момент заказа
        public decimal Price { get; set; }

        // навигация на товар
        public virtual Product Product { get; set; }

        // навигация на заказ (нужна для запросов вида i.Order.CreatedAt)
        public virtual Order Order { get; set; }
    }
}
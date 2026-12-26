namespace TeaHouse.Domain.Entities
{
    // товар 
    public class Product
    {
        // первичный ключ (Key не указан, EF определяет по имени Id)
        public int Id { get; set; }

        // id категории товара
        public int CategoryId { get; set; }

        // название товара
        public string Name { get; set; }

        // описание товара
        public string Description { get; set; }

        // закупочная цена
        public decimal PurchasePrice { get; set; }

        // цена продажи
        public decimal SalePrice { get; set; }

        // остаток на складе
        public int StockQuantity { get; set; }

        // активен ли товар в каталоге
        public bool IsActive { get; set; }

        // путь к картинке товара
        public string ImagePath { get; set; }
    }
}
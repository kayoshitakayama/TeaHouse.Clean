namespace TeaHouse.Interfaces.DTO
{
    // DTO для редактирования товара
    public class EditProductDto
    {
        // id товара
        public int Id { get; set; }

        // название
        public string Name { get; set; }

        // описание
        public string Description { get; set; }

        // закупочная цена
        public decimal PurchasePrice { get; set; }

        // цена продажи
        public decimal SalePrice { get; set; }

        // остаток на складе
        public int StockQuantity { get; set; }

        // активен ли товар
        public bool IsActive { get; set; }
    }
}
using System.Collections.Generic;

namespace TeaHouse.Domain.Entities
{
    // категория товаров
    public class Category
    {
        // первичный ключ
        public int Id { get; set; }

        // название категории
        public string Name { get; set; }

        // описание категории
        public string Description { get; set; }

        // товары в этой категории
        public virtual ICollection<Product> Products { get; set; }
    }
}
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaHouse.Domain.Entities
{
    [Table("products")]
    public class Product
    {
        [Column("id_product")]
        public int Id { get; set; }

        [Column("id_category")]
        public int CategoryId { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("price")]
        public decimal Price { get; set; }

        [Column("stock_quantity")]
        public int StockQuantity { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("image_path")]
        public string ImagePath { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaHouse.Domain.Entities
{
    [Table("order_items")]
    public class OrderItem
    {
        [Key]
        [Column("id_order_item")]
        public int Id { get; set; }

        [Column("id_order")]
        public int OrderId { get; set; }

        [Column("id_product")]
        public int ProductId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("price")]
        public decimal Price { get; set; }

        public virtual Product Product { get; set; }

    }
}
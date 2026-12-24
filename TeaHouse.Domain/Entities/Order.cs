using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaHouse.Domain.Entities
{
    [Table("orders")]
    public class Order
    {
        [Key]
        [Column("id_order")]
        public int Id { get; set; }

        [Column("id_user")]
        public int UserId { get; set; }

        [Column("id_sale_point")]
        public int? SalePointId { get; set; } // Может быть null при доставке

        [Column("total_cost")]
        public decimal TotalCost { get; set; }

        [Column("delivery_address")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Column("order_status")]
        public string OrderStatus { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("delivery_type")]
        public string DeliveryType { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
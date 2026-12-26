using System;
using System.Collections.Generic;

namespace TeaHouse.Domain.Entities
{
    // заказ товаров
    public class Order
    {
        // первичный ключ
        public int Id { get; set; }

        // id пользователя, сделавшего заказ
        public int UserId { get; set; }

        // id точки продаж, null если доставка
        public int? SalePointId { get; set; }

        // итоговая сумма заказа
        public decimal TotalCost { get; set; }

        // адрес доставки (пусто если самовывоз)
        public string DeliveryAddress { get; set; } = string.Empty;

        // статус заказа
        public string OrderStatus { get; set; }

        // дата создания заказа
        public DateTime CreatedAt { get; set; }

        // тип доставки (pickup, delivery и т.п.)
        public string DeliveryType { get; set; }

        // позиции заказа
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
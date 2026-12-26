using System;
using System.Collections.Generic;

namespace TeaHouse.Interfaces.DTO
{
    // DTO заказа для отображения
    public class OrderDto
    {
        // id заказа
        public int Id { get; set; }

        // id пользователя
        public int UserId { get; set; }

        // id точки продаж, null если доставка
        public int? SalePointId { get; set; }

        // адрес точки продаж (для отображения)
        public string SalePointAddress { get; set; }

        // итоговая сумма заказа
        public decimal TotalCost { get; set; }

        // адрес доставки
        public string DeliveryAddress { get; set; }

        // статус заказа
        public string OrderStatus { get; set; }

        // дата создания
        public DateTime CreatedAt { get; set; }

        // тип доставки
        public string DeliveryType { get; set; }

        // позиции заказа
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}
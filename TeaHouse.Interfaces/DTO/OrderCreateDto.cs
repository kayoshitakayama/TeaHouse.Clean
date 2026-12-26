using System.Collections.Generic;

namespace TeaHouse.Interfaces.DTO
{
    // DTO для создания нового заказа
    public class OrderCreateDto
    {
        // id пользователя, оформляющего заказ
        public int UserId { get; set; }

        // id точки продаж, null если доставка
        public int? SalePointId { get; set; }

        // адрес доставки (пусто при самовывозе)
        public string DeliveryAddress { get; set; }

        // тип доставки (pickup, delivery)
        public string DeliveryType { get; set; }

        // список товаров в заказе
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
    }
}
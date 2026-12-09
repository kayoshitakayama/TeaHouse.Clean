using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeaHouse.Interfaces.DTO
{
    public class OrderCreateDto
    {
        public int UserId { get; set; }
        public int? SalePointId { get; set; } // null, если доставка
        public string DeliveryAddress { get; set; }
        public string DeliveryType { get; set; }
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
    }
}
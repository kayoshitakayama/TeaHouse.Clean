using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    public interface IOrderService
    {
        OrderDto CreateOrder(OrderCreateDto dto);
        List<SalePointDto> GetSalePoints();
    }
}
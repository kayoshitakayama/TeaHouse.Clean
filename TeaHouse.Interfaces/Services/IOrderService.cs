using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    public interface IOrderService
    {
        decimal CalculateDeliveryCost(string deliveryType, decimal itemsTotal);
        decimal CalculateAmountToFreeDelivery(string deliveryType, decimal itemsTotal);
        OrderDto CreateOrder(OrderCreateDto dto);
        List<SalePointDto> GetSalePoints();

        List<OrderDto> GetUserOrders(int userId);
        decimal GetUserTotalSpent(int userId);
        OrderDto GetOrderDetails(int orderId);
    }
}
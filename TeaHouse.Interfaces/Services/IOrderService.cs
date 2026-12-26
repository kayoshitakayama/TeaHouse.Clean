using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    // сервис заказов
    public interface IOrderService
    {
        // рассчитать стоимость доставки
        decimal CalculateDeliveryCost(string deliveryType, decimal itemsTotal);

        // сколько осталось до бесплатной доставки
        decimal CalculateAmountToFreeDelivery(string deliveryType, decimal itemsTotal);

        // создать заказ
        OrderDto CreateOrder(OrderCreateDto dto);

        // получить список точек продаж для выбора
        List<SalePointDto> GetSalePoints();

        // получить заказы пользователя
        List<OrderDto> GetUserOrders(int userId);

        // общая сумма потраченная пользователем
        decimal GetUserTotalSpent(int userId);

        // детали конкретного заказа
        OrderDto GetOrderDetails(int orderId);
    }
}
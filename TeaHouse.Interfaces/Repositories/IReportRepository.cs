using System;
using System.Collections.Generic;
using TeaHouse.Domain.Entities;

namespace TeaHouse.Interfaces.Repositories
{
    // репозиторий отчётов — возвращает только сущности/сырые данные
    public interface IReportRepository
    {
        // заказы за период (с позициями и товарами)
        List<Order> GetOrdersForPeriod(DateTime startDate, DateTime endDate);

        // позиции заказов за период (для выручки)
        List<OrderItem> GetOrderItemsForPeriod(DateTime startDate, DateTime endDate);

        // агрегат: productId -> суммарное количество
        List<(int ProductId, int Quantity)> GetProductPurchaseCounts();

        // агрегат: salePointId -> количество заказов
        List<(int SalePointId, int OrdersCount)> GetSalePointOrderCounts();
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly TeaHouseDbContext _db;

        public ReportRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public List<OrderDto> GetOrdersForPeriod(DateTime startDate, DateTime endDate)
        {
            return _db.Orders
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    SalePointId = o.SalePointId,
                    TotalCost = o.TotalCost,
                    DeliveryAddress = o.DeliveryAddress,
                    OrderStatus = o.OrderStatus,
                    CreatedAt = o.CreatedAt,
                    DeliveryType = o.DeliveryType
                })
                .ToList();
        }

        public RevenueReportDto GetRevenueReport(DateTime startDate, DateTime endDate)
        {
            // Получаем заказы за период вместе с позициями и товарами
            var orders = _db.Orders
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate.Date.AddDays(1))
                .Select(o => new
                {
                    o.Id,
                    o.TotalCost,
                    // Считаем выручку: (Цена продажи - Закупочная цена) * Количество
                    Revenue = o.OrderItems.Sum(oi => (oi.Price - oi.Product.PurchasePrice) * oi.Quantity)
                })
                .ToList();

            var result = new RevenueReportDto
            {
                DateFrom = startDate,
                DateTo = endDate,
                TotalRevenue = orders.Sum(o => o.Revenue),
                Orders = orders.Select(o => new OrderRevenueDto
                {
                    OrderId = o.Id,
                    TotalCost = o.TotalCost,
                    Revenue = o.Revenue
                }).ToList()
            };

            return result;
        }
    }
}
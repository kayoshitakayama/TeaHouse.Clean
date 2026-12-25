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
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt < endDate.Date.AddDays(1))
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
            var endExclusive = endDate.Date.AddDays(1);

            var orderData = _db.Orders
                .Where(o => o.CreatedAt >= startDate.Date && o.CreatedAt < endExclusive)
                .Select(o => new
                {
                    o.Id,
                    o.CreatedAt,
                    o.TotalCost,
                    Revenue = o.OrderItems.Sum(oi => (oi.Price - oi.Product.PurchasePrice) * oi.Quantity)
                })
                .ToList();

            var result = new RevenueReportDto
            {
                DateFrom = startDate.Date,
                DateTo = endDate.Date,
                TotalRevenue = orderData.Sum(o => o.Revenue),
                OrdersCount = orderData.Count,
                Orders = orderData.Select(o => new OrderRevenueDto
                {
                    OrderId = o.Id,
                    CreatedAt = o.CreatedAt,
                    TotalCost = o.TotalCost,
                    Revenue = o.Revenue
                }).ToList()
            };

            // Если период <= 62 дней — группируем по дням, иначе по месяцам
            int days = (endDate.Date - startDate.Date).Days + 1;
            if (days <= 62)
            {
                result.ChartPoints = orderData
                    .GroupBy(o => o.CreatedAt.Date)
                    .OrderBy(g => g.Key)
                    .Select(g => new ChartPointDto
                    {
                        Label = g.Key.ToString("dd.MM"),
                        Revenue = g.Sum(x => x.Revenue)
                    })
                    .ToList();
            }
            else
            {
                result.ChartPoints = orderData
                    .GroupBy(o => new DateTime(o.CreatedAt.Year, o.CreatedAt.Month, 1))
                    .OrderBy(g => g.Key)
                    .Select(g => new ChartPointDto
                    {
                        Label = g.Key.ToString("MM.yyyy"),
                        Revenue = g.Sum(x => x.Revenue)
                    })
                    .ToList();
            }

            return result;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий отчётов — только доступ к данным, без бизнес-логики
    public class ReportRepository : IReportRepository
    {
        private readonly TeaHouseDbContext _db;

        public ReportRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // заказы за период с позициями и товарами
        public List<Order> GetOrdersForPeriod(DateTime startDate, DateTime endDate)
        {
            var endExclusive = endDate.Date.AddDays(1);
            return _db.Orders
                .Where(o => o.CreatedAt >= startDate.Date && o.CreatedAt < endExclusive)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .AsNoTracking()
                .ToList();
        }

        // позиции заказов за период
        public List<OrderItem> GetOrderItemsForPeriod(DateTime startDate, DateTime endDate)
        {
            var endExclusive = endDate.Date.AddDays(1);
            return _db.OrderItems
                .Where(i => i.Order.CreatedAt >= startDate.Date && i.Order.CreatedAt < endExclusive)
                .Include(i => i.Product)
                .AsNoTracking()
                .ToList();
        }

        // агрегат: сколько раз купили каждый товар
        public List<(int ProductId, int Quantity)> GetProductPurchaseCounts()
        {
            return _db.OrderItems
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Quantity)
                .AsNoTracking()
                .ToList()
                .Select(x => (x.ProductId, x.Quantity))
                .ToList();
        }

        // агрегат: количество заказов по точкам продаж
        public List<(int SalePointId, int OrdersCount)> GetSalePointOrderCounts()
        {
            return _db.Orders
                .Where(o => o.SalePointId != null)
                .GroupBy(o => o.SalePointId.Value)
                .Select(g => new { SalePointId = g.Key, OrdersCount = g.Count() })
                .OrderByDescending(x => x.OrdersCount)
                .AsNoTracking()
                .ToList()
                .Select(x => (x.SalePointId, x.OrdersCount))
                .ToList();
        }
    }
}
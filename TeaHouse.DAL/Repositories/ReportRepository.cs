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
    }
}
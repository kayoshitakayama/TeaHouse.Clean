using System;
using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Repositories
{
    public interface IReportRepository
    {
        List<OrderDto> GetOrdersForPeriod(DateTime startDate, DateTime endDate);
        RevenueReportDto GetRevenueReport(DateTime startDate, DateTime endDate);
    }
}
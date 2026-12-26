using System;
using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    // сервис отчётов
    public interface IReportService
    {
        List<OrderDto> GetOrdersForPeriod(DateTime startDate, DateTime endDate);
        RevenueReportDto GetRevenueReport(DateTime startDate, DateTime endDate);
        AverageCheckReportDto GetAverageCheckReport(DateTime startDate, DateTime endDate);
        List<PopularProductDto> GetPopularProducts();
        List<PopularSalePointDto> GetPopularSalePoints();
    }
}
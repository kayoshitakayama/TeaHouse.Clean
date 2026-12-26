using System;
using System.Collections.Generic;
using System.Linq;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;

namespace TeaHouse.BLL.Services
{
    // сервис отчётов — бизнес-логика и сборка DTO
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _uow;

        public ReportService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // заказы за период
        public List<OrderDto> GetOrdersForPeriod(DateTime startDate, DateTime endDate)
        {
            return _uow.Reports.GetOrdersForPeriod(startDate, endDate)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    SalePointId = o.SalePointId,
                    TotalCost = o.TotalCost,
                    DeliveryAddress = o.DeliveryAddress,
                    OrderStatus = o.OrderStatus,
                    CreatedAt = o.CreatedAt,
                    DeliveryType = o.DeliveryType,
                    Items = o.OrderItems.Select(i => new OrderItemDto
                    {
                        ProductId = i.ProductId,
                        ProductName = i.Product?.Name,
                        Quantity = i.Quantity,
                        Price = i.Price
                    }).ToList()
                })
                .ToList();
        }

        // отчёт по выручке
        public RevenueReportDto GetRevenueReport(DateTime startDate, DateTime endDate)
        {
            var orders = _uow.Reports.GetOrdersForPeriod(startDate, endDate);

            // выручка = сумма (цена продажи - закупочная) * количество
            var orderRevenues = orders.Select(o => new OrderRevenueDto
            {
                OrderId = o.Id,
                CreatedAt = o.CreatedAt,
                TotalCost = o.TotalCost,
                Revenue = o.OrderItems.Sum(i => (i.Price - i.Product.PurchasePrice) * i.Quantity)
            }).ToList();

            var result = new RevenueReportDto
            {
                DateFrom = startDate.Date,
                DateTo = endDate.Date,
                TotalRevenue = orderRevenues.Sum(o => o.Revenue),
                OrdersCount = orderRevenues.Count,
                Orders = orderRevenues
            };

            // <= 62 дней — по дням, иначе по месяцам
            int days = (endDate.Date - startDate.Date).Days + 1;
            result.ChartPoints = days <= 62
                ? orderRevenues
                    .GroupBy(o => o.CreatedAt.Date)
                    .OrderBy(g => g.Key)
                    .Select(g => new ChartPointDto
                    {
                        Label = g.Key.ToString("dd.MM"),
                        Revenue = g.Sum(x => x.Revenue)
                    }).ToList()
                : orderRevenues
                    .GroupBy(o => new DateTime(o.CreatedAt.Year, o.CreatedAt.Month, 1))
                    .OrderBy(g => g.Key)
                    .Select(g => new ChartPointDto
                    {
                        Label = g.Key.ToString("MM.yyyy"),
                        Revenue = g.Sum(x => x.Revenue)
                    }).ToList();

            return result;
        }

        // отчёт по среднему чеку
        public AverageCheckReportDto GetAverageCheckReport(DateTime startDate, DateTime endDate)
        {
            var orders = _uow.Reports.GetOrdersForPeriod(startDate, endDate)
                .Select(o => new OrderRevenueDto
                {
                    OrderId = o.Id,
                    CreatedAt = o.CreatedAt,
                    TotalCost = o.TotalCost
                }).ToList();

            int count = orders.Count;
            decimal total = orders.Sum(o => o.TotalCost);

            return new AverageCheckReportDto
            {
                DateFrom = startDate.Date,
                DateTo = endDate.Date,
                OrdersCount = count,
                TotalCost = total,
                AverageCheck = count > 0 ? total / count : 0m,
                Orders = orders
            };
        }

        // популярные товары
        public List<PopularProductDto> GetPopularProducts()
        {
            var counts = _uow.Reports.GetProductPurchaseCounts();
            var products = _uow.Products.GetAll().ToDictionary(p => p.Id);
            var categories = _uow.Categories.GetAll().ToDictionary(c => c.Id, c => c.Name);

            return counts
                .Where(x => products.ContainsKey(x.ProductId))
                .Select(x =>
                {
                    var p = products[x.ProductId];
                    return new PopularProductDto
                    {
                        ProductId = x.ProductId,
                        Name = p.Name,
                        CategoryName = categories.TryGetValue(p.CategoryId, out var cn) ? cn : "",
                        Price = p.SalePrice,
                        PurchaseCount = x.Quantity
                    };
                })
                .ToList();
        }

        // популярные точки продаж
        public List<PopularSalePointDto> GetPopularSalePoints()
        {
            var counts = _uow.Reports.GetSalePointOrderCounts();
            var points = _uow.SalePoints.GetAll().ToDictionary(p => p.Id);

            return counts
                .Where(x => points.ContainsKey(x.SalePointId))
                .Select(x =>
                {
                    var sp = points[x.SalePointId];
                    return new PopularSalePointDto
                    {
                        SalePointId = x.SalePointId,
                        Name = sp.Name,
                        Address = sp.Address,
                        OrdersCount = x.OrdersCount
                    };
                })
                .ToList();
        }
    }
}
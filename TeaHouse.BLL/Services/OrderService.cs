using System;
using System.Collections.Generic;
using System.Linq;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;

namespace TeaHouse.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;

        public OrderService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        private const decimal FreeDeliveryThreshold = 2000m;
        private const decimal DeliveryPrice = 300m;

        public decimal CalculateDeliveryCost(string deliveryType, decimal itemsTotal)
        {
            if (deliveryType == "Delivery" && itemsTotal > 0 && itemsTotal < FreeDeliveryThreshold)
                return DeliveryPrice;
            return 0m;
        }

        public decimal CalculateAmountToFreeDelivery(string deliveryType, decimal itemsTotal)
        {
            if (deliveryType == "Delivery" && itemsTotal > 0 && itemsTotal < FreeDeliveryThreshold)
                return FreeDeliveryThreshold - itemsTotal;
            return 0m;
        }

        public OrderDto CreateOrder(OrderCreateDto dto)
        {
            var user = _uow.Users.GetById(dto.UserId);
            if (user == null) throw new Exception("Пользователь не найден");

            if (dto.Items == null || dto.Items.Count == 0) throw new Exception("Корзина пуста");

            var order = new Order
            {
                UserId = dto.UserId,
                SalePointId = dto.SalePointId,
                DeliveryType = dto.DeliveryType,
                DeliveryAddress = dto.DeliveryType == "Delivery"
                    ? (dto.DeliveryAddress ?? string.Empty)
                    : (string.IsNullOrWhiteSpace(dto.DeliveryAddress) ? string.Empty : dto.DeliveryAddress),
                OrderStatus = "Created",
                CreatedAt = DateTime.Now
            };

            if (dto.DeliveryType == "Delivery" && string.IsNullOrWhiteSpace(order.DeliveryAddress))
                throw new Exception("Адрес доставки обязателен");

            if (dto.DeliveryType == "Pickup" && order.SalePointId == null)
                throw new Exception("Точка самовывоза обязательна");

            foreach (var itemDto in dto.Items)
            {
                var product = _uow.Products.GetById(itemDto.ProductId);
                if (product == null) throw new Exception("Товар не найден");
                if (product.StockQuantity < itemDto.Quantity) throw new Exception($"Недостаточно товара «{product.Name}»");

                product.StockQuantity -= itemDto.Quantity;
                _uow.Products.Update(product);

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = itemDto.Quantity,
                    Price = product.SalePrice
                });
            }

            decimal itemsTotal = order.OrderItems.Sum(i => i.Price * i.Quantity);
            decimal delivery = CalculateDeliveryCost(dto.DeliveryType, itemsTotal);
            order.TotalCost = itemsTotal + delivery;

            _uow.Orders.Create(order);
            _uow.Save();

            return new OrderDto
            { 
                Id = order.Id,
                UserId = order.UserId,
                SalePointId = order.SalePointId,
                TotalCost = order.TotalCost,
                DeliveryAddress = order.DeliveryAddress,
                OrderStatus = order.OrderStatus,
                CreatedAt = order.CreatedAt,
                DeliveryType = order.DeliveryType
            };
        }

        public List<SalePointDto> GetSalePoints()
        {
            return _uow.SalePoints.GetAll()
                .Where(p => p.IsActive)
                .Select(p => new SalePointDto { Id = p.Id, Name = p.Name, Address = p.Address })
                .ToList();
        }

        public List<OrderDto> GetUserOrders(int userId)
        {
            return _uow.Orders.GetByUserId(userId)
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

        public decimal GetUserTotalSpent(int userId)
        {
            return _uow.Orders.GetByUserId(userId).Sum(o => o.TotalCost);
        }

        public OrderDto GetOrderDetails(int orderId)
        {
            var order = _uow.Orders.GetById(orderId);
            if (order == null) return null;

            var items = _uow.OrderItems.GetAll()
                .Where(oi => oi.OrderId == orderId)
                .Select(oi =>
                {
                    var prod = _uow.Products.GetById(oi.ProductId);
                    return new OrderItemDto
                    {
                        ProductId = oi.ProductId,
                        Quantity = oi.Quantity,
                        Price = oi.Price,
                        ProductName = prod?.Name
                    };
                })
                .ToList();

            // Для отображения названия товара в окне деталей можно догрузить Product
            var products = _uow.Products.GetAll().ToDictionary(p => p.Id, p => p.Name);
            foreach (var it in items)
            {
                // OrderItemDto не имеет Name — если нужно имя, см. п.1.3
            }

            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                SalePointId = order.SalePointId,
                TotalCost = order.TotalCost,
                DeliveryAddress = order.DeliveryAddress,
                OrderStatus = order.OrderStatus,
                CreatedAt = order.CreatedAt,
                DeliveryType = order.DeliveryType,
                Items = items
            };
        }

    }
}
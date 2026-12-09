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
                DeliveryAddress = dto.DeliveryAddress,
                OrderStatus = "Created",
                CreatedAt = DateTime.Now
            };

            decimal total = 0;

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

                total += product.SalePrice * itemDto.Quantity;
            }

            order.TotalCost = total;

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
    }
}
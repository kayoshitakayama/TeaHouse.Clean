using System;
using System.Collections.Generic;
using System.Linq;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;

namespace TeaHouse.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;

        public ProductService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            return _uow.Products.GetAll()
                .Where(p => p.IsActive)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    CategoryId = p.CategoryId,
                    Name = p.Name,
                    Description = p.Description,
                    SalePrice = p.SalePrice,
                    StockQuantity = p.StockQuantity,
                    IsActive = p.IsActive,
                    ImagePath = p.ImagePath
                })
                .ToList();
        }

        public ProductDto GetProductById(int id)
        {
            var p = _uow.Products.GetById(id);
            if (p == null) return null;

            return new ProductDto
            {
                Id = p.Id,
                CategoryId = p.CategoryId,
                Name = p.Name,
                Description = p.Description,
                SalePrice = p.SalePrice,
                StockQuantity = p.StockQuantity,
                IsActive = p.IsActive,
                ImagePath = p.ImagePath
            };
        }
    }
}
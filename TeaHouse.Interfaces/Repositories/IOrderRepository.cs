using System;
using System.Collections.Generic;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.Interfaces.Repositories
{
    public interface IOrderRepository : IRepository<Order>
    {
        List<Order> GetByUserId(int userId);
    }
}
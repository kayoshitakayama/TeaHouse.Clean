using System.Collections.Generic;
using TeaHouse.Domain.Entities;

namespace TeaHouse.Interfaces.Repositories
{
    // репозиторий заказов
    public interface IOrderRepository : IRepository<Order>
    {
        // получить все заказы пользователя
        List<Order> GetByUserId(int userId);
    }
}
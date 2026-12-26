using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    // сервис товаров
    public interface IProductService
    {
        // получить все товары
        IEnumerable<ProductDto> GetAllProducts();

        // получить товар по id
        ProductDto GetProductById(int id);
    }
}
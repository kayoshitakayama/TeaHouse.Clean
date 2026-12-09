using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    public interface IProductService
    {
        IEnumerable<ProductDto> GetAllProducts();
        ProductDto GetProductById(int id);
    }
}
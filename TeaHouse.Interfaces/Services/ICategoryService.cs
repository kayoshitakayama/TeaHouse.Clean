using System.Collections.Generic;
using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    // сервис категорий
    public interface ICategoryService
    {
        // получить все категории
        IEnumerable<CategoryDto> GetAllCategories();
    }
}
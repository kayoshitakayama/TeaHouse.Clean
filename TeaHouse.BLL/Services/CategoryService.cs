using System.Collections.Generic;
using System.Linq;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;

namespace TeaHouse.BLL.Services
{
    // сервис категорий
    public class CategoryService : ICategoryService
    {
        // единица работы
        private readonly IUnitOfWork _uow;

        // конструктор
        public CategoryService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // получить все категории в виде DTO
        public IEnumerable<CategoryDto> GetAllCategories()
        {
            return _uow.Categories.GetAll()
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .ToList();
        }
    }
}
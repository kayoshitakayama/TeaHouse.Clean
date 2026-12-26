using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий категорий
    public class CategoryRepository : ICategoryRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;

        // конструктор
        public CategoryRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все категории
        public IEnumerable<Category> GetAll() => _db.Categories.ToList();

        // категория по id
        public Category GetById(int id) => _db.Categories.Find(id);

        // добавить категорию
        public void Create(Category item) => _db.Categories.Add(item);

        // обновить категорию
        public void Update(Category item) => _db.Entry(item).State = EntityState.Modified;

        // удалить категорию по id
        public void Delete(int id)
        {
            var entity = _db.Categories.Find(id);
            if (entity != null) _db.Categories.Remove(entity);
        }
    }
}
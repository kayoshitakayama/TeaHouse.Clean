using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий товаров
    public class ProductRepository : IProductRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;

        // конструктор
        public ProductRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все товары
        public IEnumerable<Product> GetAll() => _db.Products.ToList();

        // товар по id
        public Product GetById(int id) => _db.Products.Find(id);

        // добавить товар
        public void Create(Product item) => _db.Products.Add(item);

        // обновить товар
        public void Update(Product item) => _db.Entry(item).State = EntityState.Modified;

        // удалить товар по id
        public void Delete(int id)
        {
            var entity = _db.Products.Find(id);
            if (entity != null) _db.Products.Remove(entity);
        }
    }
}
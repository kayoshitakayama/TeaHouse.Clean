using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly TeaHouseDbContext _db;

        public ProductRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Product> GetAll() => _db.Products.ToList();
        public Product GetById(int id) => _db.Products.Find(id);
        public void Create(Product item) => _db.Products.Add(item);
        public void Update(Product item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.Products.Find(id);
            if (entity != null) _db.Products.Remove(entity);
        }
    }
}
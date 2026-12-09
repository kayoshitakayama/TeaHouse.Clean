using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly TeaHouseDbContext _db;

        public CategoryRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Category> GetAll() => _db.Categories.ToList();
        public Category GetById(int id) => _db.Categories.Find(id);
        public void Create(Category item) => _db.Categories.Add(item);
        public void Update(Category item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.Categories.Find(id);
            if (entity != null) _db.Categories.Remove(entity);
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly TeaHouseDbContext _db;

        public UserRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        public IEnumerable<User> GetAll() => _db.Users.ToList();
        public User GetById(int id) => _db.Users.Find(id);
        public void Create(User item) => _db.Users.Add(item);
        public void Update(User item) => _db.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var entity = _db.Users.Find(id);
            if (entity != null) _db.Users.Remove(entity);
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;
using TeaHouse.Interfaces.Repositories;

namespace TeaHouse.DAL.Repositories
{
    // репозиторий пользователей
    public class UserRepository : IUserRepository
    {
        // контекст БД
        private readonly TeaHouseDbContext _db;
        public UserRepository(TeaHouseDbContext db)
        {
            _db = db;
        }

        // все пользователи
        public IEnumerable<User> GetAll() => _db.Users.ToList();

        // пользователь по id
        public User GetById(int id) => _db.Users.Find(id);

        // добавить пользователя
        public void Create(User item) => _db.Users.Add(item);

        // обновить пользователя
        public void Update(User item) => _db.Entry(item).State = EntityState.Modified;

        // удалить пользователя по id
        public void Delete(int id)
        {
            var entity = _db.Users.Find(id);
            if (entity != null) _db.Users.Remove(entity);
        }
    }
}
using System;
using System.Linq;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;

namespace TeaHouse.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;

        public UserService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public UserDto GetUserById(int id)
        {
            var user = _uow.Users.GetById(id);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Phone = user.Phone,
                Role = user.Role,
                FullName = user.FullName,
                RegistrationDate = user.RegistrationDate
            };
        }

        public UserDto Authenticate(string phone, string password)
        {
            var user = _uow.Users.GetAll().FirstOrDefault(u => u.Phone == phone && u.Password == password);
            if (user == null) return null;
            return new UserDto { Id = user.Id, Phone = user.Phone, Role = user.Role, FullName = user.FullName, RegistrationDate = user.RegistrationDate };
        }
    }
}
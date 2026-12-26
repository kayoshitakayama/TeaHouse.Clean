using System;
using System.Linq;
using TeaHouse.Interfaces;
using TeaHouse.Interfaces.DTO;
using TeaHouse.Interfaces.Services;

namespace TeaHouse.BLL.Services
{
    // сервис пользователей
    public class UserService : IUserService
    {
        // единица работы
        private readonly IUnitOfWork _uow;

        // конструктор
        public UserService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // получить пользователя по id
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

        // аутентификация по телефону и паролю
        public UserDto Authenticate(string phone, string password)
        {
            // грузит всех пользователей и фильтрует
            var user = _uow.Users.GetAll().FirstOrDefault(u => u.Phone == phone && u.Password == password);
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

        // обновить профиль пользователя
        public void UpdateProfile(int userId, string fullName, string phone)
        {
            var user = _uow.Users.GetById(userId);
            if (user == null) throw new Exception("Пользователь не найден");

            if (string.IsNullOrWhiteSpace(fullName))
                throw new Exception("ФИО не может быть пустым");

            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 10)
                throw new Exception("Введите корректный номер телефона");

            user.FullName = fullName.Trim();
            user.Phone = phone.Trim();

            _uow.Users.Update(user);
            _uow.Save();
        }
    }
}
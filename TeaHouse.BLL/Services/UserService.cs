using System;
using System.Linq;
using System.Text.RegularExpressions;
using TeaHouse.Domain.Entities;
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

        // регистрация
        public UserDto Register(string fullName, string phone, string password)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new Exception("Введите ФИО");

            if (string.IsNullOrWhiteSpace(phone))
                throw new Exception("Введите телефон");

            var digits = new string(phone.Where(char.IsDigit).ToArray());
            if (digits.Length != 11 || (digits[0] != '7' && digits[0] != '8'))
                throw new Exception("Некорректный номер телефона");

            if (string.IsNullOrWhiteSpace(password) || password.Length < 5)
                throw new Exception("Пароль должен содержать минимум 5 символов");

            // нормализуем телефон: +7XXXXXXXXXX
            if (digits[0] == '8') digits = "7" + digits.Substring(1);
            var normalizedPhone = "+" + digits;

            var existing = _uow.Users.GetAll().FirstOrDefault(u => u.Phone == normalizedPhone);
            if (existing != null)
                throw new Exception("Пользователь с таким телефоном уже зарегистрирован");

            var user = new User
            {
                FullName = fullName.Trim(),
                Phone = normalizedPhone,
                Password = password.Trim(),
                Role = "client",
                RegistrationDate = DateTime.Now
            };

            _uow.Users.Create(user);
            _uow.Save();

            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Phone = user.Phone,
                Role = user.Role,
                RegistrationDate = user.RegistrationDate
            };
        }
    }
}
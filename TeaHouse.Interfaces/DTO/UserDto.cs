using System;

namespace TeaHouse.Interfaces.DTO
{
    // DTO пользователя (без пароля)
    public class UserDto
    {
        // id пользователя
        public int Id { get; set; }

        // телефон
        public string Phone { get; set; }

        // роль
        public string Role { get; set; }

        // ФИО
        public string FullName { get; set; }

        // дата регистрации
        public DateTime RegistrationDate { get; set; }
    }
}
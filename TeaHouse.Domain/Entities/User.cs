using System;

namespace TeaHouse.Domain.Entities
{
    // пользователь системы
    public class User
    {
        // первичный ключ
        public int Id { get; set; }

        // телефон (используется как логин)
        public string Phone { get; set; }

        // пароль 
        public string Password { get; set; }

        // роль пользователя (admin, client)
        public string Role { get; set; }

        // ФИО пользователя
        public string FullName { get; set; }

        // дата регистрации
        public DateTime RegistrationDate { get; set; }
    }
}
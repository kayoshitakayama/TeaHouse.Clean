using TeaHouse.Interfaces.DTO;

namespace TeaHouse.Interfaces.Services
{
    // сервис пользователей
    public interface IUserService
    {
        // получить пользователя по id
        UserDto GetUserById(int id);

        // аутентификация по телефону и паролю
        UserDto Authenticate(string phone, string password);

        // обновить профиль пользователя
        void UpdateProfile(int userId, string fullName, string phone);
        // регистрация нового клиента; возвращает созданного пользователя
        UserDto Register(string fullName, string phone, string password);
    }
}
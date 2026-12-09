using TeaHouse.Interfaces.DTO;
namespace TeaHouse.Interfaces.Services
{
    public interface IUserService
    {
        UserDto GetUserById(int id);
        UserDto Authenticate(string phone, string password); 
    }
}
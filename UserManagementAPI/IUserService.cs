using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public interface IUserService
    {
        IEnumerable<User> GetAll();
        User? GetById(int id);
        User Create(UserDto dto);
        User? Update(int id, UserDto dto);
        bool Delete(int id);
        bool EmailExists(string email, int? excludeId = null);
    }
}

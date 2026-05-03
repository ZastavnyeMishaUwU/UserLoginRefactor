using UserLoginRefactor.Models;

namespace UserLoginRefactor.Services
{
    public interface IUserService
    {
        List<User> GetAll();

        User? GetByEmail(string email);

        User? GetById(int id);

        void Add(CreateUserViewModel model);

        bool LoginByPasswordHash(string email, string password, out User? user);

        bool LoginByInitialPassword(string email, string initialPassword, out User? user);
    }
}
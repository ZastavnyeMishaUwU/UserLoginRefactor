using UserLoginRefactor.Models;

namespace UserLoginRefactor.Services
{
    public class UserService : IUserService
    {
        private static List<User> users = new List<User>();
        private static int nextId = 1;

        private readonly IPasswordService passwordService;

        public UserService(IPasswordService passwordService)
        {
            this.passwordService = passwordService;

            SeedUsers();
        }

        public List<User> GetAll()
        {
            return users;
        }

        public User? GetByEmail(string email)
        {
            return users.FirstOrDefault(user =>
                user.Email.ToLower() == email.ToLower());
        }

        public User? GetById(int id)
        {
            return users.FirstOrDefault(user => user.Id == id);
        }

        public void Add(CreateUserViewModel model)
        {
            User user = new User
            {
                Id = nextId++,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PasswordHash = passwordService.HashPassword(model.Password),
                CreatedAt = DateTime.Now
            };

            users.Add(user);
        }

        public bool LoginByPasswordHash(string email, string password, out User? user)
        {
            user = GetByEmail(email);

            if (user == null)
            {
                return false;
            }

            return passwordService.VerifyPassword(password, user.PasswordHash);
        }

        public bool LoginByInitialPassword(string email, string initialPassword, out User? user)
        {
            user = GetByEmail(email);

            if (user == null)
            {
                return false;
            }

            string initialPasswordHash = passwordService.HashPassword(initialPassword);

            return initialPasswordHash == user.PasswordHash;
        }

        private void SeedUsers()
        {
            if (users.Count > 0)
            {
                return;
            }

            users.Add(new User
            {
                Id = nextId++,
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@gmail.com",
                PasswordHash = passwordService.HashPassword("1234"),
                CreatedAt = DateTime.Now
            });

            users.Add(new User
            {
                Id = nextId++,
                FirstName = "Test",
                LastName = "Student",
                Email = "test@gmail.com",
                PasswordHash = passwordService.HashPassword("1111"),
                CreatedAt = DateTime.Now
            });
        }
    }
}
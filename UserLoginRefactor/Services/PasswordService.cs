using System.Security.Cryptography;
using System.Text;

namespace UserLoginRefactor.Services
{
    public class PasswordService : IPasswordService
    {
        public string HashPassword(string password)
        {
            using SHA256 sha256 = SHA256.Create();

            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hashBytes = sha256.ComputeHash(bytes);

            StringBuilder builder = new StringBuilder();

            foreach (byte b in hashBytes)
            {
                builder.Append(b.ToString("x2"));
            }

            return builder.ToString();
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            string newHash = HashPassword(password);

            return newHash == passwordHash;
        }
    }
}
using System.Security.Cryptography;
using System.Text;
using UserManagementWebAPI.Services.Interfaces;

namespace UserManagementWebAPI.Services.Implementation
{
    public class PasswordEncrypter : IPasswordEncrypter
    {
        public Task CreateHashandSalt(string Password, out byte[] hash, out byte[] salt)
        {
            using var hmac = new HMACSHA512();

            salt = hmac.Key;
            hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(Password));
           return Task.CompletedTask;
        }

       
    }
}
 
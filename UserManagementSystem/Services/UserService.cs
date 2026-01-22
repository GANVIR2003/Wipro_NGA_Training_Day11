using UserManagementSystem.Models;
using UserManagementSystem.Security;
using Serilog;
using System.Collections.Generic;

namespace UserManagementSystem.Services
{
    public class UserService
    {
        private Dictionary<string, User> users = new();

        public void Register(string username, string password, string email)
        {
            try
            {
                users[username] = new User
                {
                    Username = username,
                    HashedPassword = PasswordHasher.HashPassword(password),
                    EncryptedEmail = EncryptionService.Encrypt(email)
                };

                Log.Information("User registered: {Username}", username);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Registration failed");
                throw new ApplicationException("Registration error");
            }
        }

        public bool Authenticate(string username, string password)
        {
            try
            {
                if (!users.ContainsKey(username))
                    return false;

                string hash = PasswordHasher.HashPassword(password);
                return users[username].HashedPassword == hash;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Authentication error");
                return false;
            }
        }
    }
}


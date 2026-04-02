using System;
using System.Collections.Generic;
using System.Text;
using AntonioArgos.Data;
using AntonioArgos.Models;
using System.Security.Cryptography;
using System.Text;

namespace AntonioArgos.Services
{
   public class AuthService
    {
        private readonly ArgosDatabase _db;

        public AuthService(ArgosDatabase db)
        {
            _db = db;
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            var existing = await _db.GetUserAsync(username);
            if (existing != null)
                return false;

            var user = new User
            {
                Username = username,
                Password = Hash(password)
            };

            await _db.SaveUserAsync(user);
            return true;
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            var user = await _db.GetUserAsync(username);
            if (user == null)
                return false;

            return user.Password == Hash(password);
        }

        private string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }

}

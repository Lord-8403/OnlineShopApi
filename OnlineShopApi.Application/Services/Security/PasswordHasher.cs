using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using OnlineShopApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Common.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        public string HashPassword(string password)
        {
            byte[] b = System.Text.Encoding.UTF8.GetBytes(password);
            System.Security.Cryptography.SHA1 h = System.Security.Cryptography.SHA1.Create();
            byte[] hashed = h.ComputeHash(b);
            string hashedPassword = Convert.ToBase64String(hashed);

            return hashedPassword;
        }
        public bool VerifyPassword(string password, string storedHash)
        {
            byte[] b = System.Text.Encoding.UTF8.GetBytes(password);
            System.Security.Cryptography.SHA1 h = System.Security.Cryptography.SHA1.Create();
            byte[] hashed = h.ComputeHash(b);
            string hashedPassword = Convert.ToBase64String(hashed);

            if (hashedPassword == storedHash)
            {
                return true;
            }

            return false;
        }
    }
}

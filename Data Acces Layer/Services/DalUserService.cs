using Data_Access.Data;
using Data_Access.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data_Access.Services
{
    public class DalUserService
    {
        private readonly ComicListContext _context;
        public DalUserService(ComicListContext context) 
        {
            _context = context;
        }
        public async Task PostUserAsync(string username, string password, string email)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO users (username, password_hash, email) VALUES ({username}, {password}, {email})");
        }

        public async Task<DalUser?> GetUserByIdAsync(int userId)
        {
            DalUser? UserInformation;

            UserInformation = await _context.DalUsers.FromSqlInterpolated(
                $"SELECT * FROM users WHERE user_id = {userId}").FirstOrDefaultAsync();

            return UserInformation;
        }

        public async Task<DalUser?> GetUserByUsernameAsync(string username)
        {
            Console.WriteLine("8");
            DalUser? UserInformation;

            UserInformation = await _context.DalUsers.FromSqlInterpolated(
                $"SELECT * FROM users WHERE username = {username}").FirstOrDefaultAsync();
            Console.WriteLine("9");

            return UserInformation;
        }
    }
}

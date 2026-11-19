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
        public async Task PostUser(string username, string password, string email)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO users (user_name, password_hash, email) VALUES ({username}, {password}, {email})");
        }

        public async Task<DalUser?> GetUserByIdAsync(int userId)
        {
            DalUser? UserInformation;

            UserInformation = await _context.Users.FromSqlInterpolated(
                $"SELECT * FROM users WHERE user_id = {userId}").FirstOrDefaultAsync();

            return UserInformation;
        }
    }
}

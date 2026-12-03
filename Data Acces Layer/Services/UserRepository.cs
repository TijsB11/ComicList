using Data_Access.Data;
using Data_Access.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

using Logic.Interfaces;
using Logic.Models;

namespace Data_Access.Services
{
    public class UserRepository : IUserRepository
    {
        private readonly ComicListContext _context;
        public UserRepository(ComicListContext context)
        {
            _context = context;
        }

        public async Task<bool> DoesUserExist(int userId)
        {
            DalUser? dalUser = await _context.DalUsers.FromSqlInterpolated(
                $"SELECT * FROM users WHERE user_id = {userId}").FirstOrDefaultAsync();

            if (dalUser == null)
                return false;
            return true;
        }

        public async Task PostUserAsync(string username, string password, string email)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO users (username, password_hash, email) VALUES ({username}, {password}, {email})");
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            DalUser? du = await _context.DalUsers.FromSqlInterpolated(
                $"SELECT * FROM users WHERE user_id = {userId}").FirstOrDefaultAsync();

            User user = new User(du.UserId, du.Username, du.Password, du.Email);

            return user;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            DalUser? du = await _context.DalUsers.FromSqlInterpolated(
                $"SELECT * FROM users WHERE username = {username}").FirstOrDefaultAsync();

            User user = new User(du.UserId, du.Username, du.Password, du.Email);

            return user;
        }
    }
}

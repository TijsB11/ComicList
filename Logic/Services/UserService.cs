using System;
using System.Collections.Generic;
using System.Text;
using Logic.Interfaces;
using Logic.Models;

namespace Logic.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository dalUserService) 
        {
            _userRepository = dalUserService;
        }

        public async Task PostUserAsync(string username, string password, string email)
        {
            await _userRepository.PostUserAsync(username, password, email);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            User? User = await _userRepository.GetUserByIdAsync(id);

            return User;
        }

        public async Task<User?> LoginRequestAsync(string username, string password)
        {
            User? user = await _userRepository.GetUserByUsernameAsync(username);

            if (user == null)
            {
                throw new ArgumentException("user not found");
            }
            if (user.Password != password)
            {
                throw new ArgumentException("wrong password");
            }
            return user;
        }
    }
}

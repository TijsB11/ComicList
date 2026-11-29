using System;
using System.Collections.Generic;
using System.Text;

using Data_Access.Services;
using Data_Access.Entities;
using Logic.Models;

namespace Logic.Services
{
    public class UserService
    {
        private readonly DalUserService _dalUserService;
        public UserService(DalUserService dalUserService) 
        {
            _dalUserService = dalUserService;
        }

        public async Task PostUserAsync(string username, string password, string email)
        {
            await _dalUserService.PostUserAsync(username, password, email);
        }

        public async Task<DalUser?> GetUserByIdAsync(int id)
        {
            DalUser? dalUser = await _dalUserService.GetUserByIdAsync(id);

            return dalUser;
        }

        public async Task<DalUser?> LoginRequestAsync(string username, string password)
        {
            DalUser? dalUser = await _dalUserService.GetUserByUsernameAsync(username);

            if (dalUser == null)
            {
                throw new ArgumentException("user not found");
            }
            if (dalUser.Password != password)
            {
                throw new ArgumentException("wrong password");
            }
            return dalUser;
        }
    }
}

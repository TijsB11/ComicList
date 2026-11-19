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
            await _dalUserService.PostUser(username, password, email);
        }

        public async Task<DalUser?> GetUserByIdAsync(int id)
        {
            DalUser dalUser = await _dalUserService.GetUserByIdAsync(id);

            return dalUser;
        }
    }
}

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

using Data_Access.Data;
using System.Reflection.Metadata;
using System.ComponentModel.DataAnnotations;

namespace Data_Access.Entities
{
    public class DalUser
    {
        
        [Key] public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
       
        private readonly ComicListContext _context;
        public DalUser(int userId, string username, string password, string email)
        {
            this.UserId = userId;
            this.Username = username;
            this.Password = password;
            this.Email = email;
        }
        
    }
}

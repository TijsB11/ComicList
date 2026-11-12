using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ComicList.Models;
using ComicList.Data;

namespace ComicList.Pages
{
    public class UserModel : PageModel
    {
        private readonly ComicListContext _context;

        public UserModel(ComicListContext context)
        {
            _context = context;
        }

        public User? UserInformation { get; set; }

        public void OnGet()
        {
            Console.WriteLine($"Console test");
        }

        public async Task OnPostAddUserAsync(string userName, string email)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO users (user_name, password_hash, email) VALUES ({userName}, 'noPassword', {email})");
        }

        public async Task OnGetReadUserAsync(int userId)
        {
            UserInformation = await _context.Users.FromSqlInterpolated(
                $"SELECT * FROM users WHERE user_id = {userId}").FirstOrDefaultAsync();
        }
    }
}

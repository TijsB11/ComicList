using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using Data_Access.Entities;
using Logic.Services;
using Presentation.Entities;

namespace Presentation.Pages
{
    public class UsersModel : PageModel
    {

        public DalUser? UserInformation { get; set; }

        private readonly UserService _userService;

        public UsersModel(UserService userService)
        {
            _userService = userService;
        }

        public void OnGet()
        {
        }

        public async Task OnPostAddUserAsync(string username, string password, string email)
        {
            await _userService.PostUserAsync(username, password, email);
        }
        public async Task OnGetReadUserAsync(int userId)
        {
            UserInformation = await _userService.GetUserByIdAsync(userId);
        }
    }
}

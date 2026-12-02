using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

using Logic.Models;
using Logic.Services;

namespace Presentation.Pages
{
    public class LoginModel : PageModel
    {
        private readonly UserService _userService;

        public string? LoginError;

        public LoginModel(UserService userService)
        {
            _userService = userService;
        }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostLogin(string username, string password)
        {
            User? user;
            try
            {
                user = await _userService.LoginRequestAsync(username, password);
            }
            catch (Exception ex)
            {
                LoginError = ex.Message;
                return Page();
            }

            if (user == null)
            {
                LoginError = "user not found";
                return Page();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.UserId.ToString()),
                new Claim(ClaimTypes.Name,user.Username)
            };

            var identity = new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,principal);

            return RedirectToPage("/Users");
        }
    }
}
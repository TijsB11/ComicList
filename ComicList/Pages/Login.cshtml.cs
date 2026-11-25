using Data_Access.Entities;
using Logic.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Presentation.Pages
{
    public class LoginModel : PageModel
    {
        private readonly UserService _userService;

        public string? LoginError;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(UserService userService)
        {
            _userService = userService;
        }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostLogin(string username, string password)
        {
            try
            {
                DalUser? user = await _userService.LoginRequest(username, password);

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
            catch (Exception ex)
            {
                LoginError = ex.Message;
                return Page();
            }
        }
    }
}
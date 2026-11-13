using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Presentation.Data;

namespace Presentation.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ComicListContext _context;

        public IndexModel(ComicListContext context)
        {
            _context = context;
        }

        public IActionResult OnGetLogIn(string userName)
        {
            return RedirectToPage("/Series");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ComicList.Models;
using ComicList.Data;

namespace ComicList.Pages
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

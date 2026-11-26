using Data_Access.Entities;
using Logic.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Presentation.Entities;

namespace Presentation.Pages
{
    public class IndexModel : PageModel
    {
        private int UserInSessionId;
        public List<Logic.Models.Series> series = new();

        private readonly SeriesService _seriesService;
        public IndexModel(SeriesService seriesService)
        {
            _seriesService = seriesService;
        }

        public async Task OnGetAsync()
        {
            Console.WriteLine("onget aangeroepen");
            UserInSessionId = 1;
            series = await _seriesService.GetAllSeriesByUserIdAsync(UserInSessionId);
        }
    }
}
 
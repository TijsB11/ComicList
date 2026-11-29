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
        private int UserInSessionId = 1;
        public List<Logic.Models.Series> Series = new();

        private readonly SeriesService _seriesService;
        public IndexModel(SeriesService seriesService)
        {
            _seriesService = seriesService;
        }

        public async Task OnGetAsync()
        {
            await LoadSeriesAsync();
        }

        public async Task LoadSeriesAsync()
        {
            Series = await _seriesService.GetAllSeriesByUserIdAsync(UserInSessionId);
        }

        public async Task<IActionResult> OnPostUpdateChaptersReadAsync(int seriesId, int chaptersRead)
        {
            await _seriesService.UpdateChaptersReadAsync(UserInSessionId, seriesId, chaptersRead);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostChaptersReadWithButtonAsync(int seriesId, int chaptersRead, int change)
        {
            chaptersRead += change;
            await _seriesService.UpdateChaptersReadAsync(UserInSessionId, seriesId, chaptersRead);
            return RedirectToPage();
        }
    }
}
 
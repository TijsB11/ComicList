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
            await LoadSeries();
        }

        public async Task LoadSeries()
        {
            Series = await _seriesService.GetAllSeriesByUserIdAsync(UserInSessionId);
        }

        public async Task<IActionResult> OnPostUpdateChaptersRead(int seriesId, int chaptersRead)
        {
            await _seriesService.UpdateChaptersRead(UserInSessionId, seriesId, chaptersRead);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostChaptersReadPlusOne(int seriesId, int chaptersRead)
        {
            chaptersRead++;
            await _seriesService.UpdateChaptersRead(UserInSessionId, seriesId, chaptersRead);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostChaptersReadMinusOne(int seriesId, int chaptersRead)
        {
            chaptersRead--;
            await _seriesService.UpdateChaptersRead(UserInSessionId, seriesId, chaptersRead);
            return RedirectToPage();
        }
    }
}
 
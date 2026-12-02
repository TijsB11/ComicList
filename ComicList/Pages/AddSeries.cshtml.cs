using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Logic.Services;
using Logic.Models;

namespace Presentation.Pages
{
    public class AddSeriesModel : PageModel
    {
        int UserId = 1;
        private readonly SeriesService _seriesService;
        public AddSeriesModel(SeriesService seriesService)
        {
            _seriesService = seriesService;
        }

        public List<Series> nonFollowedSeries = new List<Series>();

        public async Task OnGet()
        {
            nonFollowedSeries = await _seriesService.GetAllNonFollowedSeriesAsync(UserId);
        }
        
        public async Task<IActionResult> OnPostCreateSeries(string title)
        {
            Series series = await _seriesService.MakeNewSeriesAsync(title);

            return RedirectToPage("/SeriesPage", new { seriesId = series.SeriesId });
        }

        public async Task<IActionResult> OnPostFollowSeries(int seriesId)
        {
            await _seriesService.ConnectSeriesToUserAsync(UserId, seriesId);
            return RedirectToPage();
        }
    }
}

using Logic.DTOs;
using Logic.Models;
using Logic.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Presentation.Pages
{
    public class SeriesPageModel : PageModel
    {
        private readonly SeriesService _seriesService;

        public SeriesPageModel(SeriesService seriesService)
        {
            _seriesService = seriesService;
        }
        
        public int userId = 1;
        public Series? series;
        public string? errorMessage;

        public async Task<IActionResult> OnGet(int seriesId)
        {
            await GetSeriesInformation(seriesId);
            return Page();
        }

        public async Task GetSeriesInformation(int seriesId)
        {
            try
            {
                series = await _seriesService.GetSeriesPageInformationAsync(userId, seriesId);
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        public async Task<IActionResult> OnPostFollowSeries(int seriesId)
        {
            await _seriesService.ConnectSeriesToUserAsync(userId, seriesId);
            return RedirectToPage("/SeriesPage", new { seriesId = seriesId });
        }

        public async Task<IActionResult> OnPostUnfollowSeries(int seriesId)
        {
            await _seriesService.DisconnectSeriesToUserAsync(userId, seriesId);
            return RedirectToPage("/SeriesPage", new { seriesId = seriesId });
        }

        public async Task<IActionResult> OnPostUpdateSeriesAsync(int seriesId, bool connected, string title, string description, string genre, string cover)
        {
            UpdateSeries series = new UpdateSeries(seriesId, connected, title, description, genre, cover);
            await _seriesService.UpdateSeriesAsync(series);
            return RedirectToPage("/SeriesPage", new { seriesId = seriesId });
        }
    }
}

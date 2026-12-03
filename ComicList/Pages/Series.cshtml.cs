using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using Logic.Models;
using Logic.Services;


namespace Presentation.Pages
{
    public class SeriesModel : PageModel
    {
        public string error = "geen error";
        private int UserId = 1;

        private readonly SeriesService _seriesService;

        public SeriesModel(SeriesService seriesService)
        {
            _seriesService = seriesService;
        }
        public void OnGet()
        {
        }

        public async Task OnPostMakeSeriesAsync(string title)
        {
            await _seriesService.MakeNewSeriesAsync(title);
        }

        public async Task OnPostEditSeriesAsync(UpdateSeries series)
        {

            await _seriesService.UpdateSeriesAsync(new UpdateSeries(series.SeriesId, series.Connected, series.Title, series.Description, series.Genre, series.Cover));
        }

        public async Task OnPostFollowSeries(int seriesId)
        {
            try
            {
                await _seriesService.ConnectSeriesToUserAsync(UserId,  seriesId);
            }
            catch(Exception ex)
            {
                error = ex.Message;
            }
        }
    }
}

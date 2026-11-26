using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using Data_Access.Entities;
using Logic.Services;
using Presentation.Entities;


namespace Presentation.Pages
{
    public class SeriesModel : PageModel
    {
        public string error = "geen error";
        private int UserInSessionId = 1;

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
        public async Task OnPostEditSeriesAsync(int seriesId, string? title, string? description, string? genre, string? cover)
        {
            await _seriesService.EditSeriesAsync(seriesId, title, description, genre, cover);
        }

        public async Task OnPostFollowSeries(int seriesId)
        {
            try
            {
                await _seriesService.ConnectSeriesToUserAsync(UserInSessionId,  seriesId);
            }
            catch(Exception ex)
            {
                error = ex.Message;
            }
        }

        /*
        public Series? SeriesInformation;

        public async Task OnGetReadSeriesAsync(int seriesId)
        {
            SeriesInformation = await _context.Series.FromSqlInterpolated(
            $"SELECT * FROM series WHERE series_id = {seriesId}").FirstOrDefaultAsync();
        }


        public List<Series> AllSeriesInformation;

        */
    }
}

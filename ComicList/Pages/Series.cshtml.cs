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
        public string postError;
        private int UserInSessionId;

        private readonly SeriesService _seriesService;

        public SeriesModel(SeriesService seriesService)
        {
            _seriesService = seriesService;
        }
        public void OnGet()
        {
            UserInSessionId = 1;
        }

        public async Task OnPostMakeSeriesAsync(string title)
        {
            await _seriesService.MakeNewSeriesAsync(title);
        }
        public async Task OnPostEditSeriesAsync(int seriesId, string? title, string? description, string? genre, string? cover)
        {
            await _seriesService.EditSeriesAsync(seriesId, title, description, genre, cover);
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

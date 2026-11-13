using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Presentation.Data;
using Logic.Models;


namespace Presentation.Pages
{
    public class SeriesModel : PageModel
    {
        private int UserInSessionId;
        private readonly ComicListContext _context;

        public SeriesModel(ComicListContext context)
        {
            _context = context;
        }
        public void OnGet()
        {
            UserInSessionId = 1;
        }

        public async Task OnPostMakeSeriesAsync(string title, string description, string genre, DateOnly publishDate, string cover)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO series (title, description, genre, rating, publish_date, cover) VALUES ({title}, {description}, {genre}, 10, {publishDate}, {cover})"
            );
        }

        public Series? SeriesInformation;

        public async Task OnGetReadSeriesAsync(int seriesId)
        {
            SeriesInformation = await _context.Series.FromSqlInterpolated(
            $"SELECT * FROM series WHERE series_id = {seriesId}").FirstOrDefaultAsync();
        }

        public async Task OnPostConnectSeriesToUser(int userId, int seriesId)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO user_series (user_id, series_id, last_read_at) VALUES ({userId}, {seriesId}, {DateOnly.FromDateTime(DateTime.Now)})"
            );
        }

        public List<Series> AllSeriesInformation;


    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Presentation.Entities;
using Data_Access.Data;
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
        /*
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


        public List<Series> AllSeriesInformation;

        */
    }
}

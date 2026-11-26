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
        public List<DalSeries?> series;
        public IndexModel()
        {
        }

        public void OnGet()
        {
            UserInSessionId = 1;
            //GetAllSeriesFromUserAsync(UserInSessionId);
        }
        /*
        private async void GetAllSeriesFromUserAsync(int userId)
        {
            SeriesService seriesService = new SeriesService();
            series = await seriesService.GetAllSeriesByUserIdAsync(userId);
        }
        */
    }
}
 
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
        
        public int userId;
        public Series? series;
        public string? errorMessage;

        public async Task<IActionResult> OnGet(int seriesId)
        {
            Console.WriteLine("onget aangeroepen");
            userId = 1;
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
    }
}

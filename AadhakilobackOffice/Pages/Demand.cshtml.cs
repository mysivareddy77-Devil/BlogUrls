using System.Text.Json;
using System.Text;
using AadhakiloBackOffice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;

namespace AadhakiloBackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class DemandModel : PageModel
    {
        public string Host { get; private set; }
        private readonly IConfiguration _configuration;
        public List<DailyDemand> dailyDemands { get; set; } = new();
        public string Message { get; set; } = string.Empty;
        private readonly APIService _apiService;

        public DemandModel(APIService apiService)
        {
            _apiService = apiService;
        }


        public async Task<IActionResult> OnGetAsync()
        {
            dailyDemands = await GetDailyDemand();

            if (dailyDemands.Count == 0)
            {
                Message = "No data available";
            }

            return Page();
        }

        private async Task<List<DailyDemand>> GetDailyDemand()
        {
            try
            {
                var responseContent = await _apiService.GetAPI("DailyDemand");
                dailyDemands = JsonSerializer.Deserialize<List<DailyDemand>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<DailyDemand>();
            }
            catch (Exception ex)
            {
                Message = "An error occurred while fetching data.";
            }

            return dailyDemands;
        }
    }
}

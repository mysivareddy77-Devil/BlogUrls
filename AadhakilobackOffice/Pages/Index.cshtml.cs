using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;

namespace AadhakiloBackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class IndexModel : PageModel
    {

        [BindProperty]
        public DateTime FromDate { get; set; }

        [BindProperty]
        public DateTime ToDate { get; set; }

        [BindProperty]
        public List<string> DeliveryStatus { get; set; } = new();
        public string Message { get; set; } = string.Empty;
        public List<GetOrders> getOrders { get; set; } = new();

        private readonly APIService _apiService;

        public IndexModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            string fromToDate = DateTime.Now.ToString("yyyy-MM-dd");

            FromDate = DateTime.Now;
            ToDate = DateTime.Now;
            string deliveryStatus = "";

            getOrders = await GetOrders(fromToDate, fromToDate, deliveryStatus);

            if (getOrders.Count == 0)
            {
                Message = "No data available for the selected date range.";
            }          

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string fromDate = FromDate.ToString("yyyy-MM-dd");
            string toDate = ToDate.ToString("yyyy-MM-dd");
            string deliveryStatus = DeliveryStatus != null && DeliveryStatus.Any()
    ? string.Join(",", DeliveryStatus)
    : ""; // Use the bound value

            getOrders = await GetOrders(fromDate, toDate, deliveryStatus);

            if (getOrders.Count == 0)
            {
                Message = "No data available for the selected date range.";
            }

            return Page();
        }

        private async Task<List<GetOrders>> GetOrders(string fromDate, string toDate,string deliveryStatus)
        {
            try
            {
                var data = new
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    DeliveryStatus = deliveryStatus
                };

                var responseContent = await _apiService.PostAPI("GetOrders", data);

                getOrders = JsonSerializer.Deserialize<List<GetOrders>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<GetOrders>();
            }
            catch (Exception ex)
            {
                Message = "An error occurred while fetching data.";
            }

            return getOrders;
        }
    }
}

using AadhakilobackOffice.Models;
using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakilobackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class UpdateNetPriceModel : PageModel
    {
        [BindProperty]
        public decimal NetPrice { get; set; }
        public List<GetBookingProducts> getBookingProducts { get; set; } = new List<GetBookingProducts>();

        private readonly APIService _apiService;

        public UpdateNetPriceModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadGetBookingProducts();
            return Page();
        }

        private async Task LoadGetBookingProducts()
        {
            try
            {
                string responseContent = await _apiService.GetAPI("GetBookingProducts");
                getBookingProducts = JsonSerializer.Deserialize<List<GetBookingProducts>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                // log error
            }
        }

        public async Task<IActionResult> OnPostUpdateAsync(int id)
        {
            try
            {
                string key = $"NetPrice_{id}";
                if (Request.Form.ContainsKey(key))
                {
                    decimal newNetPrice = Convert.ToDecimal(Request.Form[key]);

                    var body = new { Id = id, NetPrice = newNetPrice };
                    await _apiService.PostAPI("UpdateNetPrice", body);
                }

                // Reload list
                await LoadGetBookingProducts();
            }
            catch (Exception ex)
            {
                // log error
            }

            return Page();
        }
    }
}

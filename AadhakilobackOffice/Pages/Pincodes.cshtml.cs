using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakiloBackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class PincodesModel : PageModel
    {
        private readonly APIService _apiService;
        public List<OperatedPinCodes> OperatedPinCodesList { get; set; } = new List<OperatedPinCodes>();

        [BindProperty]
        public string NewPincode { get; set; }

        [BindProperty]
        public bool IsActive { get; set; }

        [BindProperty]
        public int PincodeId { get; set; }

        [BindProperty]
        public string AllowedPinCodes { get; set; }

        public PincodesModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadPincodes();

            return Page();
        }

        private async Task LoadPincodes()
        {
            try
            {
                string responseContent = await _apiService.GetAPI("GetPinCodes");
                OperatedPinCodesList = JsonSerializer.Deserialize<List<OperatedPinCodes>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {

            }
        }


        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(NewPincode))
            {
                ModelState.AddModelError("", "Pincode is required.");
                await LoadPincodes();
                return Page();
            }
            string agentName = User.Identity?.Name ?? "Unknown";

            var payload = new
            {
                AllowedPinCodes = NewPincode,
                UpdatedBy= agentName,
                IsActive = IsActive
            };

            try
            {
                await _apiService.PostAPI("AddPinCodes", payload);
            }
            catch (Exception ex)
            {
                // Optional: log error or show error message
            }

            return RedirectToPage(); // Refresh page after adding
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync()
        {
            string agentName = User.Identity?.Name ?? "Unknown";
            var payload = new
            {
                AllowedPinCodes = AllowedPinCodes,
                UpdatedBy= agentName,
                IsActive = IsActive
            };

            try
            {
                await _apiService.PostAPI("UpdatePinCodes", payload);
            }
            catch (Exception ex)
            {
                // Optional: log error or show message
            }

            return RedirectToPage(); // Refresh the page to show updated status
        }

    }
}

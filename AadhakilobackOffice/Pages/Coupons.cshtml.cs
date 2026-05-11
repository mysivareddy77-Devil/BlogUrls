using AadhakiloBackOffice.Models;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AadhakiloBackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class CouponsModel : PageModel
    {
        private readonly APIService _apiService;

        public List<Coupons> CouponsList { get; set; } = new();

        [BindProperty]
        public Coupons NewCoupon { get; set; } = new();

        [BindProperty]
        public Coupons UpdatedCoupon { get; set; } = new();

        public CouponsModel(APIService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadCoupons();
            return Page();
        }

        public async Task<IActionResult> OnPostAddCouponAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadCoupons();
                return Page();
            }

            try
            {
                string agentName = User.Identity?.Name ?? "Unknown";
                NewCoupon.UpdatedBy = agentName;
                await _apiService.PostAPI("AddCoupons", NewCoupon);
                TempData["SuccessMessage"] = "Coupon added successfully!";
            }
            catch
            {
                TempData["ErrorMessage"] = "Failed to add coupon.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateCouponAsync()
        {
            if (UpdatedCoupon == null || UpdatedCoupon.Id == 0)
            {
                TempData["ErrorMessage"] = "Invalid coupon update request.";
                return RedirectToPage();
            }

            try
            {
                string agentName = User.Identity?.Name ?? "Unknown";
                UpdatedCoupon.UpdatedBy = agentName;
                string req = JsonSerializer.Serialize(UpdatedCoupon);
                await _apiService.PostAPI("UpdateCoupons", UpdatedCoupon);
                TempData["SuccessMessage"] = "Coupon updated successfully!";
            }
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to update coupon.";
            }

            return RedirectToPage();
        }

        private async Task LoadCoupons()
        {
            try
            {
                string responseContent = await _apiService.GetAPI("GetCoupons");
                CouponsList = JsonSerializer.Deserialize<List<Coupons>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<Coupons>();
            }
            catch
            {
                CouponsList = new List<Coupons>();
            }
        }
    }
}

using AadhakilobackOffice.data;
using AadhakiloBackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace AadhakilobackOffice.Pages
{
    [Authorize(Roles = "Admin,Agent")]
    public class MakeCallModel : PageModel
    {
        private readonly APIService _apiService;

        private readonly UserManager<ApplicationUser> _userManager;

        public MakeCallModel(
            APIService apiService,
            UserManager<ApplicationUser> userManager)
        {
            _apiService = apiService;
            _userManager = userManager;
        }

        [BindProperty]
        public string FromNumber { get; set; }

        [BindProperty]
        public string ToNumber { get; set; }

        public string Message { get; set; }

        public async Task OnGetAsync()
        {
            // Get logged-in user
            var user = await _userManager.GetUserAsync(User);

            if (user != null)
            {
                // Auto fill agent phone number
                FromNumber = user.PhoneNumber;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                var payload = new
                {
                    From = FromNumber,
                    To = ToNumber
                };

                var response = await _apiService.PostAPI("AadhakiloPartner/connect-call", payload);

                if (!response.IsNullOrEmpty())
                {
                    Message = "Call initiated successfully.";
                }
                else
                {
                    Message = "Failed to initiate call.";
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }

            return Page();
        }
    }
}